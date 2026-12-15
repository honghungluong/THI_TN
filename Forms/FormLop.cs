using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // NHẬP LỚP: danh sách lớp của cơ sở đang đăng nhập + tìm theo tên lớp, lọc theo khoa.
    // Chức năng: Thêm, Xóa, Phục hồi, Ghi, Làm mới. Chỉ nhóm COSO được sửa; TRUONG, GIANGVIEN chỉ xem.
    public partial class FormLop : Form
    {
        private const string TAT_CA = "";
        private DataTable dtLop, dtKhoa;
        private BoHoanTac hoanTac;
        private bool coQuyenSua;
        private bool dangNap;

        public FormLop()
        {
            InitializeComponent();
        }

        private void FormLop_Load(object sender, EventArgs e)
        {
            coQuyenSua = Program.mGroup == "COSO";
            dgvLop.ReadOnly = !coQuyenSua;
            btnThem.Enabled = btnXoa.Enabled = coQuyenSua;
            if (!coQuyenSua) lblTieuDe.Text = "NHẬP LỚP (CHỈ XEM)";

            hoanTac = new BoHoanTac(dgvLop, "MALOP") { DuocSua = () => coQuyenSua };
            hoanTac.DaThayDoi += (s, a) => CapNhatNut();
            NapDuLieu();
        }

        private void NapDuLieu()
        {
            dangNap = true;
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();

                dtKhoa = new DataTable("KHOA");
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT RTRIM(MAKH) AS MAKH, TENKH FROM dbo.KHOA ORDER BY MAKH", Program.conn))
                    da.Fill(dtKhoa);
                colMAKH.DataSource = dtKhoa;
                colMAKH.DisplayMember = "TENKH";
                colMAKH.ValueMember = "MAKH";

                // Lọc theo khoa: "Tất cả" + các khoa của cơ sở
                string khoaDangChon = cmbLocKhoa.SelectedValue as string;
                DataTable dtLoc = dtKhoa.Copy();
                DataRow tatCa = dtLoc.NewRow();
                tatCa["MAKH"] = TAT_CA; tatCa["TENKH"] = "(Tất cả)";
                dtLoc.Rows.InsertAt(tatCa, 0);
                cmbLocKhoa.DisplayMember = "TENKH";
                cmbLocKhoa.ValueMember = "MAKH";
                cmbLocKhoa.DataSource = dtLoc;
                cmbLocKhoa.SelectedValue = khoaDangChon ?? TAT_CA;
                if (cmbLocKhoa.SelectedIndex < 0) cmbLocKhoa.SelectedIndex = 0;

                dtLop = new DataTable("LOP");
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT RTRIM(MALOP) AS MALOP, RTRIM(TENLOP) AS TENLOP, RTRIM(MAKH) AS MAKH FROM dbo.LOP ORDER BY MALOP",
                    Program.conn))
                    da.Fill(dtLop);
                foreach (DataColumn c in dtLop.Columns) c.ReadOnly = false;
                ThemCotTimKiem(dtLop, "TENLOP", "TIM");

                bdsLop.DataSource = dtLop;
                // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
                dgvLop.DataSource = bdsLop;
                hoanTac.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangNap = false;
            }
            Loc_Changed(null, EventArgs.Empty);
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && hoanTac.SoThaoTac > 0;
            btnGhi.Enabled = coQuyenSua && dtLop != null && dtLop.GetChanges() != null;
        }

        // Tìm theo tên lớp (không phân biệt hoa thường / dấu) và lọc theo khoa
        private void Loc_Changed(object sender, EventArgs e)
        {
            if (dangNap || dtLop == null) return;
            List<string> dk = new List<string>();
            string theoTen = LocTheoTen("TIM", txtTim.Text);
            if (theoTen.Length > 0) dk.Add(theoTen);
            string khoa = cmbLocKhoa.SelectedValue as string;
            if (!string.IsNullOrEmpty(khoa)) dk.Add("MAKH = '" + khoa.Replace("'", "''") + "'");
            bdsLop.Filter = string.Join(" AND ", dk);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Validate();
            bdsLop.EndEdit();
            txtTim.Clear(); // bỏ lọc theo tên để thấy dòng mới (giữ lọc khoa)

            string khoa = cmbLocKhoa.SelectedValue as string;
            if (string.IsNullOrEmpty(khoa) && dtKhoa.Rows.Count > 0) khoa = Chuoi(dtKhoa.Rows[0]["MAKH"]);
            DataRow r = dtLop.NewRow();
            r["MALOP"] = ""; r["TENLOP"] = "";
            r["MAKH"] = string.IsNullOrEmpty(khoa) ? (object)DBNull.Value : khoa;
            dtLop.Rows.Add(r);
            hoanTac.GhiThem(r);
            ChonDong(dgvLop, bdsLop, r, "colMALOP");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            Validate();
            DataRowView drv = bdsLop.Current as DataRowView;
            if (drv == null) { MessageBox.Show("Không có dòng nào để xóa.", "Thông báo"); return; }
            bdsLop.EndEdit();
            DataRow r = drv.Row;
            string ma = Chuoi(r["MALOP"]);
            try
            {
                if (r.RowState != DataRowState.Added)
                {
                    if (DemTrongCSDL("SELECT COUNT(*) FROM dbo.SINHVIEN WHERE MALOP = @ma", ma) > 0)
                    {
                        MessageBox.Show("Lớp " + ma + " vẫn còn sinh viên, không xóa được.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (DemTrongCSDL("SELECT COUNT(*) FROM dbo.GIAOVIEN_DANGKY WHERE MALOP = @ma", ma) > 0)
                    {
                        MessageBox.Show("Lớp " + ma + " đã được đăng ký thi (GIAOVIEN_DANGKY), không xóa được.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kiểm tra dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show("Xóa lớp " + ma + " - " + Chuoi(r["TENLOP"]) + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            hoanTac.Xoa(r);
        }

        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            DataRow r = hoanTac.PhucHoi();
            ChonDong(dgvLop, bdsLop, r, null);
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            Validate();
            bdsLop.EndEdit();
            if (dtLop.GetChanges() == null) { MessageBox.Show("Không có thay đổi nào để ghi.", "Thông báo"); return; }
            if (!KiemTraDuLieu()) return;

            SqlTransaction tran = null;
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
                tran = Program.conn.BeginTransaction();
                SqlDataAdapter da = new SqlDataAdapter { AcceptChangesDuringUpdate = false };
                da.InsertCommand = new SqlCommand(
                    "INSERT INTO dbo.LOP (MALOP, TENLOP, MAKH) VALUES (@MALOP, @TENLOP, @MAKH)", Program.conn, tran);
                da.InsertCommand.Parameters.AddRange(new[] {
                    P("@MALOP", SqlDbType.Char, 8, "MALOP"), P("@TENLOP", SqlDbType.VarChar, 40, "TENLOP"),
                    P("@MAKH", SqlDbType.NChar, 8, "MAKH") });
                da.UpdateCommand = new SqlCommand(
                    "UPDATE dbo.LOP SET TENLOP = @TENLOP, MAKH = @MAKH WHERE MALOP = @MALOP", Program.conn, tran);
                da.UpdateCommand.Parameters.AddRange(new[] {
                    P("@TENLOP", SqlDbType.VarChar, 40, "TENLOP"), P("@MAKH", SqlDbType.NChar, 8, "MAKH"),
                    P("@MALOP", SqlDbType.Char, 8, "MALOP", DataRowVersion.Original) });
                da.DeleteCommand = new SqlCommand("DELETE FROM dbo.LOP WHERE MALOP = @MALOP", Program.conn, tran);
                da.DeleteCommand.Parameters.Add(P("@MALOP", SqlDbType.Char, 8, "MALOP", DataRowVersion.Original));

                // Xóa trước (giải phóng tên lớp), rồi sửa, rồi thêm
                da.Update(dtLop.Select(null, null, DataViewRowState.Deleted));
                da.Update(dtLop.Select(null, null, DataViewRowState.ModifiedCurrent));
                da.Update(dtLop.Select(null, null, DataViewRowState.Added));
                tran.Commit();
                dtLop.AcceptChanges();
                hoanTac.Clear();
                MessageBox.Show("Ghi thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try { tran?.Rollback(); } catch { }
                MessageBox.Show("Ghi thất bại, chưa có thay đổi nào được lưu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KiemTraDuLieu()
        {
            List<string> loi = new List<string>();
            var con = dtLop.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).ToList();
            foreach (DataRow r in con)
            {
                string ma = Chuoi(r["MALOP"]), ten = Chuoi(r["TENLOP"]);
                if (ma.Length == 0) loi.Add("Có lớp chưa nhập mã lớp.");
                else if (ma.Length > 8 || ma.Contains(" ")) loi.Add("Mã lớp '" + ma + "' tối đa 8 ký tự, không có khoảng trắng.");
                if (ten.Length == 0) loi.Add("Lớp '" + ma + "' chưa nhập tên lớp.");
                else if (ten.Length > 40) loi.Add("Tên lớp '" + ten + "' tối đa 40 ký tự.");
                if (Chuoi(r["MAKH"]).Length == 0) loi.Add("Lớp '" + ma + "' chưa chọn khoa.");
            }
            foreach (var g in con.GroupBy(r => Chuoi(r["MALOP"]).ToUpper()).Where(g => g.Key != "" && g.Count() > 1))
                loi.Add("Mã lớp '" + g.Key + "' bị trùng.");
            foreach (var g in con.GroupBy(r => Chuoi(r["TENLOP"]).ToUpper()).Where(g => g.Key != "" && g.Count() > 1))
                loi.Add("Tên lớp '" + g.Key + "' bị trùng.");
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Distinct().Take(15)), "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Trùng với cơ sở khác: kiểm tra trên SERVER0
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    foreach (DataRow r in con)
                    {
                        string ma = Chuoi(r["MALOP"]), ten = Chuoi(r["TENLOP"]);
                        if (r.RowState == DataRowState.Added && DaTonTai(c0, "MALOP", ma))
                            loi.Add("Mã lớp '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                        bool doiTen = r.RowState == DataRowState.Added
                            || (r.RowState == DataRowState.Modified && Chuoi(r["TENLOP", DataRowVersion.Original]) != ten);
                        if (doiTen && DaTonTai(c0, "TENLOP", ten, ma))
                            loi.Add("Tên lớp '" + ten + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kiểm tra được trùng mã trên server gốc:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Take(15)), "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (DataRow r in con)
                foreach (string c in new[] { "MALOP", "TENLOP" })
                    if (!Equals(r[c], Chuoi(r[c]))) r[c] = Chuoi(r[c]);
            return true;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!XacNhanBoThayDoi(dtLop, bdsLop)) return;
            NapDuLieu();
        }

        private void FormLop_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !XacNhanBoThayDoi(dtLop, bdsLop))
                e.Cancel = true;
        }
    }
}
