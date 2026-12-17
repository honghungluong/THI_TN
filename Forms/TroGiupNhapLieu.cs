using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace THITN.Forms
{
    // Các hàm dùng chung cho form nhập liệu (Khoa, Lớp, ...)
    internal static class TroGiupNhapLieu
    {
        public static string Chuoi(object v) => v == null || v == DBNull.Value ? "" : v.ToString().Trim();

        // Bỏ dấu tiếng Việt + chữ thường, để tìm kiếm không phân biệt dấu / hoa thường
        public static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string d = s.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        // Escape chuỗi đưa vào LIKE của DataView.RowFilter / BindingSource.Filter
        public static string EscapeLike(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c == '[' || c == ']' || c == '*' || c == '%') sb.Append('[').Append(c).Append(']');
                else if (c == '\'') sb.Append("''");
                else sb.Append(c);
            }
            return sb.ToString();
        }

        // Thêm cột ẩn cotTim = BoDau(cotNguon) vào bảng và luôn cập nhật khi cotNguon đổi
        // (kể cả khi Phục hồi). Dùng cho tìm kiếm qua BindingSource.Filter.
        public static void ThemCotTimKiem(DataTable dt, string cotNguon, string cotTim)
        {
            dt.Columns.Add(cotTim, typeof(string));
            foreach (DataRow r in dt.Rows) r[cotTim] = BoDau(Chuoi(r[cotNguon]));
            dt.AcceptChanges();
            dt.ColumnChanged += (s, e) =>
            {
                if (e.Column.ColumnName == cotNguon)
                    e.Row[cotTim] = BoDau(Chuoi(e.ProposedValue));
            };
        }

        public static string LocTheoTen(string cotTim, string tuKhoa)
        {
            string k = BoDau(tuKhoa.Trim());
            return k.Length == 0 ? "" : cotTim + " LIKE '%" + EscapeLike(k) + "%'";
        }

        public static int DemTrongCSDL(string sql, string ma)
        {
            if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
            using (SqlCommand cmd = new SqlCommand(sql, Program.conn))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Gọi sp_KiemTraMaTonTai trên SERVER0 (có dữ liệu mọi cơ sở). Trả về số bản ghi trùng.
        public static bool DaTonTai(SqlConnection c0, string loai, string ma, string boQuaMaLop = null, string boQuaMaKhoa = null,
                                    string boQuaMaMon = null)
        {
            using (SqlCommand cmd = new SqlCommand("dbo.sp_KiemTraMaTonTai", c0))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@boquamalop", (object)boQuaMaLop ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@boquamakh", (object)boQuaMaKhoa ?? DBNull.Value);
                if (boQuaMaMon != null) cmd.Parameters.AddWithValue("@boquamamh", boQuaMaMon);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static SqlParameter P(string ten, SqlDbType kieu, int dai, string cot,
            DataRowVersion ver = DataRowVersion.Current)
        {
            return new SqlParameter(ten, kieu, dai, cot) { SourceVersion = ver };
        }

        // Chọn dòng r trên lưới (nếu đang hiện) và bắt đầu sửa ô cột tenCot
        public static void ChonDong(DataGridView g, BindingSource bds, DataRow r, string tenCot)
        {
            if (r == null) return;
            for (int i = 0; i < bds.Count; i++)
            {
                if (((DataRowView)bds[i]).Row != r) continue;
                bds.Position = i;
                if (tenCot != null && i < g.Rows.Count)
                {
                    g.CurrentCell = g.Rows[i].Cells[tenCot];
                    g.Focus();
                    g.BeginEdit(true);
                }
                return;
            }
        }

        public static void dgv_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Giá trị không hợp lệ: " + e.Exception.Message, "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool XacNhanBoThayDoi(DataTable dt, BindingSource bds)
        {
            bds.EndEdit();
            if (dt == null || dt.GetChanges() == null) return true;
            return MessageBox.Show("Có thay đổi chưa ghi. Bỏ các thay đổi này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }

    // Ngăn xếp hoàn tác cho 1 lưới nhập liệu: ghi lại Thêm / Xóa / Sửa ô chưa ghi vào CSDL.
    // Gắn vào DataGridView: tự bắt CellBeginEdit / CellEndEdit; khóa chính không sửa được sau khi đã ghi.
    internal class BoHoanTac
    {
        private enum Loai { Them, Xoa, Sua }

        private class HanhDong
        {
            public Loai Loai;
            public DataRow Dong;
            public object[] GiaTri;
            public DataRowState TrangThai;
            public string Cot;
            public object GiaTriCu;
        }

        private readonly Stack<HanhDong> nganXep = new Stack<HanhDong>();
        private readonly DataGridView grid;
        private readonly string cotKhoa;
        private object giaTriTruocKhiSua;

        public event EventHandler DaThayDoi;      // để form cập nhật trạng thái nút
        public Func<bool> DuocSua = () => true;   // form cho biết người dùng có quyền sửa không

        public int SoThaoTac => nganXep.Count;

        public BoHoanTac(DataGridView grid, string cotKhoa)
        {
            this.grid = grid;
            this.cotKhoa = cotKhoa;
            grid.CellBeginEdit += Grid_CellBeginEdit;
            grid.CellEndEdit += Grid_CellEndEdit;
        }

        private DataTable Bang
        {
            get
            {
                BindingSource bds = grid.DataSource as BindingSource;
                return (bds?.List as DataView)?.Table;
            }
        }

        private DataRow DongCua(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= grid.Rows.Count) return null;
            return (grid.Rows[rowIndex].DataBoundItem as DataRowView)?.Row;
        }

        private void Grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataRow r = DongCua(e.RowIndex);
            if (r == null || !DuocSua()) { e.Cancel = true; return; }
            string cot = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (cot == cotKhoa && r.RowState != DataRowState.Added)
            {
                e.Cancel = true;
                MessageBox.Show("Không được sửa mã của dòng đã ghi vào CSDL.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            giaTriTruocKhiSua = r[cot];
        }

        private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataRowView drv = e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count
                ? grid.Rows[e.RowIndex].DataBoundItem as DataRowView : null;
            if (drv == null) return;
            drv.EndEdit();
            string cot = grid.Columns[e.ColumnIndex].DataPropertyName;
            object moi = drv.Row[cot];
            if (TroGiupNhapLieu.Chuoi(moi) == TroGiupNhapLieu.Chuoi(giaTriTruocKhiSua)) return;
            nganXep.Push(new HanhDong { Loai = Loai.Sua, Dong = drv.Row, Cot = cot, GiaTriCu = giaTriTruocKhiSua });
            DaThayDoi?.Invoke(this, EventArgs.Empty);
        }

        // Ghi lại 1 lần sửa ô (dùng khi sửa qua TextBox thay vì sửa trực tiếp trên lưới)
        public void GhiSua(DataRow r, string cot, object giaTriCu)
        {
            nganXep.Push(new HanhDong { Loai = Loai.Sua, Dong = r, Cot = cot, GiaTriCu = giaTriCu });
            DaThayDoi?.Invoke(this, EventArgs.Empty);
        }

        public void GhiThem(DataRow r)
        {
            nganXep.Push(new HanhDong { Loai = Loai.Them, Dong = r });
            DaThayDoi?.Invoke(this, EventArgs.Empty);
        }

        // Xóa dòng và ghi lại để Phục hồi được
        public void Xoa(DataRow r)
        {
            nganXep.Push(new HanhDong { Loai = Loai.Xoa, Dong = r, GiaTri = r.ItemArray, TrangThai = r.RowState });
            r.Delete();
            DaThayDoi?.Invoke(this, EventArgs.Empty);
        }

        public void Clear()
        {
            nganXep.Clear();
            DaThayDoi?.Invoke(this, EventArgs.Empty);
        }

        // Hoàn tác thao tác gần nhất. Trả về dòng vừa được phục hồi (để form chọn tới), hoặc null.
        public DataRow PhucHoi()
        {
            grid.CancelEdit();
            (grid.DataSource as BindingSource)?.CancelEdit();
            DataRow dong = null;
            // Bỏ qua các thao tác không còn hoàn tác được, cho tới khi hoàn tác được 1 thao tác
            while (nganXep.Count > 0 && !HoanTac(nganXep.Pop(), out dong)) { }
            DaThayDoi?.Invoke(this, EventArgs.Empty);
            return dong;
        }

        private bool HoanTac(HanhDong h, out DataRow dong)
        {
            dong = null;
            DataRow r = h.Dong;
            switch (h.Loai)
            {
                case Loai.Them:
                    if (r.RowState == DataRowState.Detached || r.RowState == DataRowState.Deleted) return false;
                    r.Delete(); // dòng mới thêm -> bỏ hẳn
                    return true;
                case Loai.Xoa:
                    if (h.TrangThai == DataRowState.Added)
                    {
                        // dòng mới thêm rồi xóa đã rời khỏi bảng -> thêm lại dòng mới cùng giá trị
                        DataRow moi = Bang.NewRow();
                        moi.ItemArray = h.GiaTri;
                        Bang.Rows.Add(moi);
                        foreach (HanhDong k in nganXep.Where(x => x.Dong == r)) k.Dong = moi;
                        dong = moi;
                        return true;
                    }
                    if (r.RowState != DataRowState.Deleted) return false;
                    r.RejectChanges();                                          // về giá trị gốc trong CSDL
                    if (h.TrangThai == DataRowState.Modified) r.ItemArray = h.GiaTri; // giữ các sửa trước khi xóa
                    dong = r;
                    return true;
                case Loai.Sua:
                    if (r.RowState == DataRowState.Detached || r.RowState == DataRowState.Deleted) return false;
                    r[h.Cot] = h.GiaTriCu;
                    dong = r;
                    return true;
            }
            return false;
        }
    }
}
