using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace THITN.Forms
{
    // NHẬP SINH VIÊN: lớp (form chính) + sinh viên của lớp (subform).
    // Dữ liệu là phân mảnh của cơ sở đang đăng nhập (Program.conn).
    // Chức năng: Thêm, Xóa, Phục hồi (hoàn tác từng thao tác chưa ghi), Ghi.
    // Quyền: chỉ nhóm COSO được sửa; TRUONG và GIANGVIEN chỉ xem.
    public partial class FormSinhVien : Form
    {
        private readonly DataSet ds = new DataSet();
        private DataTable dtLop, dtSV, dtKhoa;
        private const string REL = "FK_LOP_SV";

        private bool coQuyenSua;
        private DataGridView gridDangChon; // grid đang được chọn (lớp hay sinh viên) để Thêm/Xóa

        // ===== Ngăn xếp hoàn tác (Phục hồi) =====
        private enum LoaiHanhDong { Them, Xoa, Sua }

        private class HanhDong
        {
            public LoaiHanhDong Loai;
            public DataTable Bang;
            public DataRow Dong;
            public object[] GiaTri;          // Xóa: giá trị của dòng lúc bị xóa
            public DataRowState TrangThai;   // Xóa: trạng thái của dòng trước khi xóa
            public string Cot;               // Sửa: cột bị sửa
            public object GiaTriCu;          // Sửa: giá trị cũ
            public object GiaTriMoi;         // Sửa: giá trị mới
        }

        private readonly Stack<HanhDong> nganXep = new Stack<HanhDong>();
        private object giaTriTruocKhiSua;

        public FormSinhVien()
        {
            InitializeComponent();
        }

        private void FormSinhVien_Load(object sender, EventArgs e)
        {
            dgvLop.AutoGenerateColumns = false;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.CellParsing += dgvSinhVien_CellParsing;

            coQuyenSua = Program.mGroup == "COSO";
            dgvLop.ReadOnly = !coQuyenSua;
            dgvSinhVien.ReadOnly = !coQuyenSua;
            btnThem.Enabled = btnXoa.Enabled = coQuyenSua;
            if (!coQuyenSua) lblTieuDe.Text = "NHẬP SINH VIÊN (CHỈ XEM)";

            gridDangChon = dgvLop;
            NapDuLieu();
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu()
        {
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();

                ds.Relations.Clear();
                ds.Tables.Clear();
                dtKhoa = LayBang("KHOA", "SELECT RTRIM(MAKH) AS MAKH, TENKH FROM dbo.KHOA ORDER BY MAKH");
                dtLop = LayBang("LOP", "SELECT RTRIM(MALOP) AS MALOP, RTRIM(TENLOP) AS TENLOP, RTRIM(MAKH) AS MAKH FROM dbo.LOP ORDER BY MALOP");
                dtSV = LayBang("SINHVIEN", "SELECT RTRIM(MASV) AS MASV, RTRIM(HO) AS HO, RTRIM(TEN) AS TEN, NGAYSINH, RTRIM(DIACHI) AS DIACHI, RTRIM(MALOP) AS MALOP FROM dbo.SINHVIEN ORDER BY MASV");
                // Quan hệ lớp - sinh viên để hiển thị dạng subform (không tạo ràng buộc, tự kiểm tra khi Ghi)
                ds.Relations.Add(REL, dtLop.Columns["MALOP"], dtSV.Columns["MALOP"], false);

                colMAKH.DataSource = dtKhoa;
                colMAKH.DisplayMember = "TENKH";
                colMAKH.ValueMember = "MAKH";

                bdsLop.DataSource = ds;
                bdsLop.DataMember = "LOP";
                bdsSinhVien.DataSource = bdsLop;
                bdsSinhVien.DataMember = REL;
                // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
                dgvLop.DataSource = bdsLop;
                dgvSinhVien.DataSource = bdsSinhVien;

                nganXep.Clear();
                CapNhatNut();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable LayBang(string ten, string sql)
        {
            DataTable dt = new DataTable(ten);
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Program.conn))
                da.Fill(dt);
            foreach (DataColumn c in dt.Columns) c.ReadOnly = false; // cột RTRIM(...) mặc định chỉ đọc
            ds.Tables.Add(dt);
            return dt;
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnGhi.Enabled = coQuyenSua && ds.HasChanges();
        }

        private void dgv_Enter(object sender, EventArgs e)
        {
            gridDangChon = (DataGridView)sender;
        }

        private static DataRow DongCua(DataGridView g, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= g.Rows.Count) return null;
            DataRowView drv = g.Rows[rowIndex].DataBoundItem as DataRowView;
            return drv?.Row;
        }

        private static string Chuoi(object v) => v == null || v == DBNull.Value ? "" : v.ToString().Trim();

        // Đưa con trỏ của grid tới dòng r, cột cot
        private static void ChonDong(DataGridView g, BindingSource bds, DataRow r, string cot)
        {
            for (int i = 0; i < bds.Count; i++)
            {
                if (((DataRowView)bds[i]).Row == r)
                {
                    bds.Position = i;
                    if (cot != null && i < g.Rows.Count)
                    {
                        g.CurrentCell = g.Rows[i].Cells[cot];
                        g.Focus();
                        g.BeginEdit(true);
                    }
                    return;
                }
            }
        }

        // ===================== SỬA TRÊN LƯỚI =====================
        private void dgv_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridView g = (DataGridView)sender;
            DataRow r = DongCua(g, e.RowIndex);
            if (r == null || !coQuyenSua) { e.Cancel = true; return; }

            // Khóa chính của dòng đã có trong CSDL thì không cho sửa
            string cot = g.Columns[e.ColumnIndex].DataPropertyName;
            if ((cot == "MALOP" && g == dgvLop || cot == "MASV") && r.RowState != DataRowState.Added)
            {
                e.Cancel = true;
                MessageBox.Show("Không được sửa mã của dòng đã ghi vào CSDL.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            giaTriTruocKhiSua = r[cot];
        }

        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView g = (DataGridView)sender;
            DataGridViewRow gr = e.RowIndex >= 0 && e.RowIndex < g.Rows.Count ? g.Rows[e.RowIndex] : null;
            DataRowView drv = gr?.DataBoundItem as DataRowView;
            if (drv == null) return;
            drv.EndEdit();

            DataRow r = drv.Row;
            string cot = g.Columns[e.ColumnIndex].DataPropertyName;
            object moi = r[cot];
            if (Equals(Chuoi(moi), Chuoi(giaTriTruocKhiSua)) && moi.GetType() == giaTriTruocKhiSua?.GetType())
                return;

            // Đổi mã của lớp mới thêm -> các SV mới thêm của lớp đó đi theo
            if (g == dgvLop && cot == "MALOP")
                DoiMaLopCuaSinhVien(Chuoi(giaTriTruocKhiSua), Chuoi(moi));

            nganXep.Push(new HanhDong
            {
                Loai = LoaiHanhDong.Sua, Bang = r.Table, Dong = r, Cot = cot,
                GiaTriCu = giaTriTruocKhiSua, GiaTriMoi = moi
            });
            CapNhatNut();
        }

        private void DoiMaLopCuaSinhVien(string maCu, string maMoi)
        {
            if (maCu.Length == 0 && maMoi.Length == 0) return;
            foreach (DataRow sv in dtSV.Rows)
                if (sv.RowState != DataRowState.Deleted && Chuoi(sv["MALOP"]) == maCu)
                    sv["MALOP"] = maMoi;
        }

        private void dgvSinhVien_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (dgvSinhVien.Columns[e.ColumnIndex].DataPropertyName != "NGAYSINH") return;
            string s = Chuoi(e.Value);
            if (s.Length == 0) { e.Value = DBNull.Value; e.ParsingApplied = true; return; }
            if (DateTime.TryParseExact(s, new[] { "dd/MM/yyyy", "d/M/yyyy" }, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime d))
            {
                e.Value = d;
                e.ParsingApplied = true;
            }
        }

        private void dgv_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            MessageBox.Show("Giá trị không hợp lệ: " + e.Exception.Message
                + "\n(Ngày sinh nhập theo dạng dd/MM/yyyy)", "Lỗi nhập liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ===================== THÊM =====================
        private void btnThem_Click(object sender, EventArgs e)
        {
            Validate();
            bdsLop.EndEdit();
            bdsSinhVien.EndEdit();

            if (gridDangChon == dgvSinhVien)
            {
                DataRowView lop = bdsLop.Current as DataRowView;
                if (lop == null)
                {
                    MessageBox.Show("Hãy chọn lớp trước khi thêm sinh viên.", "Thông báo");
                    return;
                }
                string maLop = Chuoi(lop["MALOP"]);
                if (maLop.Length == 0)
                {
                    MessageBox.Show("Lớp đang chọn chưa có mã lớp. Hãy nhập mã lớp trước.", "Thông báo");
                    return;
                }
                DataRow r = dtSV.NewRow();
                r["MASV"] = ""; r["HO"] = ""; r["TEN"] = ""; r["DIACHI"] = "";
                r["MALOP"] = maLop;
                dtSV.Rows.Add(r);
                nganXep.Push(new HanhDong { Loai = LoaiHanhDong.Them, Bang = dtSV, Dong = r });
                ChonDong(dgvSinhVien, bdsSinhVien, r, "colMASV");
            }
            else
            {
                DataRow r = dtLop.NewRow();
                r["MALOP"] = ""; r["TENLOP"] = "";
                r["MAKH"] = dtKhoa.Rows.Count > 0 ? dtKhoa.Rows[0]["MAKH"] : (object)DBNull.Value;
                dtLop.Rows.Add(r);
                nganXep.Push(new HanhDong { Loai = LoaiHanhDong.Them, Bang = dtLop, Dong = r });
                ChonDong(dgvLop, bdsLop, r, "colMALOP");
            }
            CapNhatNut();
        }

        // ===================== XÓA =====================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            Validate();
            bool laSV = gridDangChon == dgvSinhVien;
            BindingSource bds = laSV ? bdsSinhVien : bdsLop;
            DataRowView drv = bds.Current as DataRowView;
            if (drv == null)
            {
                MessageBox.Show("Không có dòng nào để xóa.", "Thông báo");
                return;
            }
            bds.EndEdit();
            DataRow r = drv.Row;

            try
            {
                if (laSV)
                {
                    string masv = Chuoi(r["MASV"]);
                    if (r.RowState != DataRowState.Added
                        && DemTrongCSDL("SELECT COUNT(*) FROM dbo.BANGDIEM WHERE MASV = @ma", masv) > 0)
                    {
                        MessageBox.Show("Sinh viên " + masv + " đã có điểm thi (BANGDIEM), không xóa được.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show("Xóa sinh viên " + masv + " - " + Chuoi(r["HO"]) + " " + Chuoi(r["TEN"]) + "?",
                            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }
                else
                {
                    string malop = Chuoi(r["MALOP"]);
                    if (r.GetChildRows(REL).Any(c => c.RowState != DataRowState.Deleted))
                    {
                        MessageBox.Show("Lớp " + malop + " vẫn còn sinh viên, không xóa được.\nHãy xóa hoặc chuyển hết sinh viên trước.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (r.RowState != DataRowState.Added
                        && DemTrongCSDL("SELECT COUNT(*) FROM dbo.GIAOVIEN_DANGKY WHERE MALOP = @ma", malop) > 0)
                    {
                        MessageBox.Show("Lớp " + malop + " đã được đăng ký thi (GIAOVIEN_DANGKY), không xóa được.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (MessageBox.Show("Xóa lớp " + malop + " - " + Chuoi(r["TENLOP"]) + "?",
                            "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kiểm tra dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            nganXep.Push(new HanhDong
            {
                Loai = LoaiHanhDong.Xoa, Bang = r.Table, Dong = r,
                GiaTri = r.ItemArray, TrangThai = r.RowState
            });
            r.Delete();
            CapNhatNut();
        }

        private int DemTrongCSDL(string sql, string ma)
        {
            if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
            using (SqlCommand cmd = new SqlCommand(sql, Program.conn))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ===================== PHỤC HỒI =====================
        // Hoàn tác thao tác gần nhất chưa ghi (Thêm / Xóa / Sửa)
        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            dgvLop.CancelEdit();
            dgvSinhVien.CancelEdit();
            bdsLop.CancelEdit();
            bdsSinhVien.CancelEdit();

            while (nganXep.Count > 0)
            {
                HanhDong h = nganXep.Pop();
                if (HoanTac(h)) break; // bỏ qua thao tác không còn hoàn tác được
            }
            CapNhatNut();
        }

        private bool HoanTac(HanhDong h)
        {
            DataRow r = h.Dong;
            switch (h.Loai)
            {
                case LoaiHanhDong.Them:
                    if (r.RowState == DataRowState.Detached || r.RowState == DataRowState.Deleted) return false;
                    r.Delete(); // dòng mới thêm -> xóa hẳn khỏi bảng
                    return true;

                case LoaiHanhDong.Xoa:
                    if (h.TrangThai == DataRowState.Added)
                    {
                        // Dòng mới thêm rồi bị xóa đã rời khỏi bảng -> thêm lại dòng mới cùng giá trị
                        DataRow moi = h.Bang.NewRow();
                        moi.ItemArray = h.GiaTri;
                        h.Bang.Rows.Add(moi);
                        foreach (HanhDong k in nganXep.Where(x => x.Dong == r)) k.Dong = moi;
                        return true;
                    }
                    if (r.RowState != DataRowState.Deleted) return false;
                    r.RejectChanges();                                   // về giá trị gốc trong CSDL
                    if (h.TrangThai == DataRowState.Modified) r.ItemArray = h.GiaTri; // giữ các sửa đổi trước khi xóa
                    return true;

                case LoaiHanhDong.Sua:
                    if (r.RowState == DataRowState.Detached || r.RowState == DataRowState.Deleted) return false;
                    if (h.Bang == dtLop && h.Cot == "MALOP")
                        DoiMaLopCuaSinhVien(Chuoi(h.GiaTriMoi), Chuoi(h.GiaTriCu));
                    r[h.Cot] = h.GiaTriCu;
                    return true;
            }
            return false;
        }

        // ===================== GHI =====================
        private void btnGhi_Click(object sender, EventArgs e)
        {
            Validate();
            bdsLop.EndEdit();
            bdsSinhVien.EndEdit();
            if (!ds.HasChanges())
            {
                MessageBox.Show("Không có thay đổi nào để ghi.", "Thông báo");
                return;
            }
            if (!KiemTraDuLieu()) return;

            SqlTransaction tran = null;
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
                tran = Program.conn.BeginTransaction();
                SqlDataAdapter daLop = TaoAdapterLop(tran);
                SqlDataAdapter daSV = TaoAdapterSV(tran);

                // Thứ tự để không vi phạm khóa ngoại SINHVIEN.MALOP -> LOP.MALOP
                daSV.Update(dtSV.Select(null, null, DataViewRowState.Deleted));
                daLop.Update(dtLop.Select(null, null, DataViewRowState.Added));
                daLop.Update(dtLop.Select(null, null, DataViewRowState.ModifiedCurrent));
                daLop.Update(dtLop.Select(null, null, DataViewRowState.Deleted));
                daSV.Update(dtSV.Select(null, null, DataViewRowState.Added));
                daSV.Update(dtSV.Select(null, null, DataViewRowState.ModifiedCurrent));

                tran.Commit();
                ds.AcceptChanges();
                nganXep.Clear();
                CapNhatNut();
                MessageBox.Show("Ghi thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try { tran?.Rollback(); } catch { }
                MessageBox.Show("Ghi thất bại, chưa có thay đổi nào được lưu:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static SqlParameter P(string ten, SqlDbType kieu, int dai, string cot,
            DataRowVersion ver = DataRowVersion.Current)
        {
            return new SqlParameter(ten, kieu, dai, cot) { SourceVersion = ver };
        }

        private SqlDataAdapter TaoAdapterLop(SqlTransaction tran)
        {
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
            return da;
        }

        private SqlDataAdapter TaoAdapterSV(SqlTransaction tran)
        {
            SqlDataAdapter da = new SqlDataAdapter { AcceptChangesDuringUpdate = false };
            da.InsertCommand = new SqlCommand(
                "INSERT INTO dbo.SINHVIEN (MASV, HO, TEN, NGAYSINH, DIACHI, MALOP) VALUES (@MASV, @HO, @TEN, @NGAYSINH, @DIACHI, @MALOP)",
                Program.conn, tran);
            da.InsertCommand.Parameters.AddRange(new[] {
                P("@MASV", SqlDbType.Char, 8, "MASV"), P("@HO", SqlDbType.VarChar, 40, "HO"),
                P("@TEN", SqlDbType.VarChar, 10, "TEN"), P("@NGAYSINH", SqlDbType.DateTime, 0, "NGAYSINH"),
                P("@DIACHI", SqlDbType.VarChar, 200, "DIACHI"), P("@MALOP", SqlDbType.Char, 8, "MALOP") });
            da.UpdateCommand = new SqlCommand(
                "UPDATE dbo.SINHVIEN SET HO = @HO, TEN = @TEN, NGAYSINH = @NGAYSINH, DIACHI = @DIACHI, MALOP = @MALOP WHERE MASV = @MASV",
                Program.conn, tran);
            da.UpdateCommand.Parameters.AddRange(new[] {
                P("@HO", SqlDbType.VarChar, 40, "HO"), P("@TEN", SqlDbType.VarChar, 10, "TEN"),
                P("@NGAYSINH", SqlDbType.DateTime, 0, "NGAYSINH"), P("@DIACHI", SqlDbType.VarChar, 200, "DIACHI"),
                P("@MALOP", SqlDbType.Char, 8, "MALOP"),
                P("@MASV", SqlDbType.Char, 8, "MASV", DataRowVersion.Original) });
            da.DeleteCommand = new SqlCommand("DELETE FROM dbo.SINHVIEN WHERE MASV = @MASV", Program.conn, tran);
            da.DeleteCommand.Parameters.Add(P("@MASV", SqlDbType.Char, 8, "MASV", DataRowVersion.Original));
            return da;
        }

        // ===================== KIỂM TRA TRƯỚC KHI GHI =====================
        private bool KiemTraDuLieu()
        {
            List<string> loi = new List<string>();
            var lopCon = dtLop.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).ToList();
            var svCon = dtSV.Rows.Cast<DataRow>().Where(r => r.RowState != DataRowState.Deleted).ToList();

            // --- Lớp ---
            foreach (DataRow r in lopCon)
            {
                string ma = Chuoi(r["MALOP"]), ten = Chuoi(r["TENLOP"]);
                if (ma.Length == 0) loi.Add("Có lớp chưa nhập mã lớp.");
                else if (ma.Length > 8 || ma.Contains(" ")) loi.Add("Mã lớp '" + ma + "' tối đa 8 ký tự, không có khoảng trắng.");
                if (ten.Length == 0) loi.Add("Lớp '" + ma + "' chưa nhập tên lớp.");
                else if (ten.Length > 40) loi.Add("Tên lớp '" + ten + "' tối đa 40 ký tự.");
                if (Chuoi(r["MAKH"]).Length == 0) loi.Add("Lớp '" + ma + "' chưa chọn khoa.");
            }
            foreach (var g in lopCon.GroupBy(r => Chuoi(r["MALOP"]).ToUpper()).Where(g => g.Key != "" && g.Count() > 1))
                loi.Add("Mã lớp '" + g.Key + "' bị trùng.");
            foreach (var g in lopCon.GroupBy(r => Chuoi(r["TENLOP"]).ToUpper()).Where(g => g.Key != "" && g.Count() > 1))
                loi.Add("Tên lớp '" + g.Key + "' bị trùng.");

            // --- Sinh viên ---
            HashSet<string> maLopCon = new HashSet<string>(lopCon.Select(r => Chuoi(r["MALOP"]).ToUpper()));
            foreach (DataRow r in svCon)
            {
                string ma = Chuoi(r["MASV"]);
                if (ma.Length == 0) loi.Add("Có sinh viên chưa nhập mã SV (lớp " + Chuoi(r["MALOP"]) + ").");
                else if (ma.Length > 8 || ma.Contains(" ")) loi.Add("Mã SV '" + ma + "' tối đa 8 ký tự, không có khoảng trắng.");
                if (Chuoi(r["HO"]).Length == 0) loi.Add("Sinh viên '" + ma + "' chưa nhập họ.");
                else if (Chuoi(r["HO"]).Length > 40) loi.Add("Họ của sinh viên '" + ma + "' tối đa 40 ký tự.");
                if (Chuoi(r["TEN"]).Length == 0) loi.Add("Sinh viên '" + ma + "' chưa nhập tên.");
                else if (Chuoi(r["TEN"]).Length > 10) loi.Add("Tên của sinh viên '" + ma + "' tối đa 10 ký tự.");
                if (Chuoi(r["DIACHI"]).Length > 200) loi.Add("Địa chỉ của sinh viên '" + ma + "' tối đa 200 ký tự.");
                if (!maLopCon.Contains(Chuoi(r["MALOP"]).ToUpper())) loi.Add("Sinh viên '" + ma + "' thuộc lớp không tồn tại.");
            }
            foreach (var g in svCon.GroupBy(r => Chuoi(r["MASV"]).ToUpper()).Where(g => g.Key != "" && g.Count() > 1))
                loi.Add("Mã SV '" + g.Key + "' bị trùng.");

            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Distinct().Take(15)), "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // --- Trùng mã với cơ sở khác: kiểm tra trên SERVER0 (có dữ liệu của cả 2 cơ sở) ---
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    foreach (DataRow r in lopCon)
                    {
                        string ma = Chuoi(r["MALOP"]);
                        if (r.RowState == DataRowState.Added && DaTonTai(c0, "MALOP", ma, null))
                            loi.Add("Mã lớp '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                        bool doiTen = r.RowState == DataRowState.Added
                            || (r.RowState == DataRowState.Modified
                                && Chuoi(r["TENLOP", DataRowVersion.Original]) != Chuoi(r["TENLOP"]));
                        if (doiTen && DaTonTai(c0, "TENLOP", Chuoi(r["TENLOP"]), ma))
                            loi.Add("Tên lớp '" + Chuoi(r["TENLOP"]) + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                    }
                    foreach (DataRow r in svCon.Where(r => r.RowState == DataRowState.Added))
                    {
                        string ma = Chuoi(r["MASV"]);
                        if (DaTonTai(c0, "MASV", ma, null))
                            loi.Add("Mã SV '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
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

            // Ghi giá trị đã cắt khoảng trắng
            foreach (DataRow r in lopCon)
                foreach (string c in new[] { "MALOP", "TENLOP" })
                    if (!Equals(r[c], Chuoi(r[c]))) r[c] = Chuoi(r[c]);
            foreach (DataRow r in svCon)
                foreach (string c in new[] { "MASV", "HO", "TEN", "DIACHI" })
                    if (r[c] != DBNull.Value && !Equals(r[c], Chuoi(r[c]))) r[c] = Chuoi(r[c]);
            return true;
        }

        // Gọi sp_KiemTraMaTonTai trên SERVER0
        private static bool DaTonTai(SqlConnection c0, string loai, string ma, string boQuaMaLop)
        {
            using (SqlCommand cmd = new SqlCommand("dbo.sp_KiemTraMaTonTai", c0))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@loai", loai);
                cmd.Parameters.AddWithValue("@ma", ma);
                cmd.Parameters.AddWithValue("@boquamalop", (object)boQuaMaLop ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ===================== LÀM MỚI / THOÁT =====================
        private bool XacNhanBoThayDoi()
        {
            bdsLop.EndEdit();
            bdsSinhVien.EndEdit();
            if (!ds.HasChanges()) return true;
            return MessageBox.Show("Có thay đổi chưa ghi. Bỏ các thay đổi này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!XacNhanBoThayDoi()) return;
            NapDuLieu();
        }

        private void FormSinhVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !XacNhanBoThayDoi())
                e.Cancel = true;
        }
    }
}
