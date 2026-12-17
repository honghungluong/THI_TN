using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // NHẬP SINH VIÊN: danh sách lớp (bên trái) + sinh viên của lớp đang chọn (subform, bên phải).
    //   TRUONG    : lớp + sinh viên của TẤT CẢ cơ sở (đọc trực tiếp từ từng server phân mảnh trong v_GetCoSo,
    //               bằng login TRUONG); thêm / sửa / xóa sinh viên ở server của cơ sở chứa lớp.
    //   COSO      : lớp + sinh viên của cơ sở mình.
    //   GIANGVIEN : chỉ xem.
    // Lớp được quản lý ở FormLop (form này không thêm / xóa lớp).
    // Nhập qua khung "Thông tin sinh viên"; mỗi thao tác ghi NGAY vào CSDL:
    //   Thêm      : xóa trắng khung để nhập sinh viên mới vào lớp đang chọn -> bấm "Thêm mới"
    //   Chọn dòng : nút đổi thành "Cập nhật" -> sửa thông tin / chuyển sang lớp khác CÙNG cơ sở
    //   Xóa       : xóa ngay sinh viên đang chọn (không xóa được nếu đã có bảng điểm)
    //   Phục hồi  : hoàn tác thao tác gần nhất đã làm trong form (chạy lệnh ngược lại)
    public partial class FormSinhVien : Form
    {
        private DataTable dtLop, dtSV, dtCoSo;   // dtCoSo: MACS, TENCS, SERVER
        private bool coQuyenSua, laTruong;
        private string maCoSo = "", tenCoSo = "";
        private bool cheDoThem;   // true: khung đang nhập sinh viên mới
        private bool dangNap;

        // ===== Ngăn xếp Phục hồi: các thao tác đã ghi vào CSDL =====
        private enum Loai { Them, Xoa, Sua }

        private class SinhVien
        {
            public string MaSV, Ho, Ten, DiaChi, MaLop;
            public DateTime? NgaySinh;
        }

        private class ThaoTac
        {
            public Loai Loai;
            public SinhVien SV;      // Thêm: SV đã thêm; Xóa: SV lúc xóa; Sửa: giá trị CŨ
            public string Server;    // server phân mảnh chứa sinh viên
        }

        private readonly Stack<ThaoTac> nganXep = new Stack<ThaoTac>();

        public FormSinhVien()
        {
            InitializeComponent();
        }

        private void FormSinhVien_Load(object sender, EventArgs e)
        {
            laTruong = Program.mGroup == "TRUONG";
            coQuyenSua = Program.mGroup == "COSO" || laTruong;
            btnThem.Enabled = coQuyenSua;
            colTENCS.Visible = laTruong;

            bdsLop.CurrentChanged += (s, a) => { if (!dangNap) DoiLop(); };
            bdsSinhVien.CurrentChanged += (s, a) => { if (!dangNap) HienThiChiTiet(); };
            NapDuLieu(null, null);
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu(string chonMaLop, string chonMaSV)
        {
            dangNap = true;
            dtCoSo = new DataTable("COSO");
            foreach (string c in new[] { "MACS", "TENCS", "SERVER" }) dtCoSo.Columns.Add(c);
            dtLop = new DataTable("LOP");
            foreach (string c in new[] { "MALOP", "TENLOP", "MACS", "TENCS", "SERVER" }) dtLop.Columns.Add(c);
            dtSV = new DataTable("SINHVIEN");
            foreach (string c in new[] { "MASV", "HO", "TEN", "HOTEN" }) dtSV.Columns.Add(c);
            dtSV.Columns.Add("NGAYSINH", typeof(DateTime));
            foreach (string c in new[] { "DIACHI", "MALOP", "SERVER" }) dtSV.Columns.Add(c);

            // TRUONG: đọc từ mọi server phân mảnh; nhóm khác: chỉ server đang đăng nhập
            List<string> dsServer = new List<string>();
            DataTable dspm = Program.bds_dspm.DataSource as DataTable;
            if (laTruong && dspm != null)
                foreach (DataRow r in dspm.Rows) dsServer.Add(Chuoi(r["TENSERVER"]));
            else
                dsServer.Add(Program.servername);

            List<string> loi = new List<string>();
            foreach (string server in dsServer)
            {
                try
                {
                    using (SqlConnection cn = MoKetNoi(server))
                    {
                        string macs = "", tencs = "";
                        // bảng COSO ở mỗi site chỉ có cơ sở của site đó
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 RTRIM(MACS), TENCS FROM dbo.COSO", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            if (rd.Read()) { macs = rd.GetString(0); tencs = rd.GetString(1); }
                        dtCoSo.Rows.Add(macs, tencs, server);
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT RTRIM(MALOP), RTRIM(TENLOP) FROM dbo.LOP ORDER BY MALOP", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            while (rd.Read())
                                dtLop.Rows.Add(rd.GetString(0), rd.GetString(1), macs, tencs, server);
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT RTRIM(MASV), RTRIM(HO), RTRIM(TEN), NGAYSINH, RTRIM(DIACHI), RTRIM(MALOP) " +
                            "FROM dbo.SINHVIEN ORDER BY MASV", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            while (rd.Read())
                            {
                                string ho = rd.IsDBNull(1) ? "" : rd.GetString(1), ten = rd.IsDBNull(2) ? "" : rd.GetString(2);
                                dtSV.Rows.Add(rd.GetString(0), ho, ten, (ho + " " + ten).Trim(),
                                    rd.IsDBNull(3) ? (object)DBNull.Value : rd.GetDateTime(3),
                                    rd.IsDBNull(4) ? "" : rd.GetString(4), rd.IsDBNull(5) ? "" : rd.GetString(5), server);
                            }
                    }
                }
                catch (SqlException ex)
                {
                    loi.Add(server + ": " + ex.Message);
                }
            }
            dtLop.AcceptChanges();
            dtSV.AcceptChanges();
            if (dtCoSo.Rows.Count > 0)
            {
                maCoSo = Chuoi(dtCoSo.Rows[0]["MACS"]);
                tenCoSo = Chuoi(dtCoSo.Rows[0]["TENCS"]);
            }
            lblCoSo.Text = laTruong ? "Tất cả cơ sở (" + dtCoSo.Rows.Count + ")" : "Cơ sở: " + maCoSo + " - " + tenCoSo;
            DatTieuDe();

            ThemCotTimKiem(dtLop, "TENLOP", "TIM");
            ThemCotTimKiem(dtSV, "HOTEN", "TIM");
            bdsLop.DataSource = dtLop;
            bdsLop.Sort = "MACS, MALOP";
            bdsSinhVien.DataSource = dtSV;
            bdsSinhVien.Sort = "MASV";
            // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
            dgvLop.DataSource = bdsLop;
            dgvSinhVien.DataSource = bdsSinhVien;
            bdsLop.Filter = LocTheoTen("TIM", txtTimLop.Text);
            if (chonMaLop != null)
            {
                int i = bdsLop.Find("MALOP", chonMaLop);
                if (i >= 0) bdsLop.Position = i;
            }
            dangNap = false;
            DoiLop();
            if (chonMaSV != null)
            {
                int i = bdsSinhVien.Find("MASV", chonMaSV);
                if (i >= 0) bdsSinhVien.Position = i;
                HienThiChiTiet();
            }
            CapNhatNut();

            if (loi.Count > 0)
                MessageBox.Show("Không đọc được dữ liệu từ " + (loi.Count == dsServer.Count ? "server" : "một số cơ sở")
                    + " (danh sách chỉ gồm các cơ sở đọc được):\n" + string.Join("\n", loi),
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Kết nối tới 1 server phân mảnh bằng login đang đăng nhập (giống Program.KetNoi)
        private static SqlConnection MoKetNoi(string server)
        {
            SqlConnection cn = new SqlConnection("Data Source=" + server + ";Initial Catalog=" + Program.database
                + ";User ID=" + Program.mlogin + ";Password=" + Program.password);
            cn.Open();
            return cn;
        }

        private void DatTieuDe()
        {
            switch (Program.mGroup)
            {
                case "TRUONG":
                    lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
                    break;
                case "COSO":
                    lblTieuDe.Text = tenCoSo.Length > 0 ? "QUẢN LÝ SINH VIÊN - " + tenCoSo.Trim().ToUpper() : "QUẢN LÝ SINH VIÊN";
                    break;
                default:
                    lblTieuDe.Text = "NHẬP SINH VIÊN (CHỈ XEM)";
                    break;
            }
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnPhucHoi.ToolTipText = nganXep.Count > 0 ? "Hoàn tác: " + MoTa(nganXep.Peek()) : "";
            btnThem.Enabled = coQuyenSua && LopDangChon != null;
        }

        // ===================== LỚP + SUBFORM SINH VIÊN =====================
        private DataRow LopDangChon => (bdsLop.Current as DataRowView)?.Row;
        private DataRow SVDangChon => (bdsSinhVien.Current as DataRowView)?.Row;

        private void LocLop_Changed(object sender, EventArgs e)
        {
            if (dtLop == null) return;
            bdsLop.Filter = LocTheoTen("TIM", txtTimLop.Text);
        }

        private void LocSV_Changed(object sender, EventArgs e)
        {
            LocSinhVien();
        }

        // Subform: chỉ sinh viên của lớp đang chọn (+ tìm theo họ tên)
        private void LocSinhVien()
        {
            if (dtSV == null) return;
            DataRow lop = LopDangChon;
            List<string> dk = new List<string>();
            dk.Add(lop == null ? "1 = 0" : "MALOP = '" + Chuoi(lop["MALOP"]).Replace("'", "''") + "'");
            string theoTen = LocTheoTen("TIM", txtTimSV.Text);
            if (theoTen.Length > 0) dk.Add(theoTen);
            bdsSinhVien.Filter = string.Join(" AND ", dk);
        }

        private void DoiLop()
        {
            DataRow lop = LopDangChon;
            lblLopDangChon.Text = lop == null ? "Chưa chọn lớp"
                : "Sinh viên của lớp " + Chuoi(lop["MALOP"]) + " - " + Chuoi(lop["TENLOP"])
                  + (laTruong ? " (" + Chuoi(lop["TENCS"]) + ")" : "");
            LocSinhVien();
            HienThiChiTiet();
            CapNhatNut();
        }

        // Combobox Lớp: chỉ các lớp cùng cơ sở (không chuyển sinh viên sang cơ sở khác)
        private void NapLopCungCoSo(string macs)
        {
            DataView dv = new DataView(dtLop, "MACS = '" + (macs ?? "").Replace("'", "''") + "'", "MALOP",
                DataViewRowState.CurrentRows);
            DataTable t = dv.ToTable(false, "MALOP", "TENLOP");
            t.Columns.Add("HIENTHI", typeof(string), "MALOP + ' - ' + TENLOP");
            cmbLop.DisplayMember = "HIENTHI";
            cmbLop.ValueMember = "MALOP";
            cmbLop.DataSource = t;
        }

        private string MaCoSoCuaLop(string malop)
        {
            DataRow l = dtLop.Rows.Cast<DataRow>().FirstOrDefault(x => Chuoi(x["MALOP"]) == malop);
            return l != null ? Chuoi(l["MACS"]) : "";
        }

        private string ServerCuaLop(string malop)
        {
            DataRow l = dtLop.Rows.Cast<DataRow>().FirstOrDefault(x => Chuoi(x["MALOP"]) == malop);
            return l != null ? Chuoi(l["SERVER"]) : Program.servername;
        }

        // ===================== KHUNG THÔNG TIN SINH VIÊN =====================
        private void HienThiChiTiet()
        {
            cheDoThem = false;
            DataRow r = SVDangChon;
            DataRow lop = LopDangChon;
            txtMaSV.Text = r != null ? Chuoi(r["MASV"]) : "";
            txtHo.Text = r != null ? Chuoi(r["HO"]) : "";
            txtTen.Text = r != null ? Chuoi(r["TEN"]) : "";
            txtDiaChi.Text = r != null ? Chuoi(r["DIACHI"]) : "";
            if (r != null && r["NGAYSINH"] != DBNull.Value)
            {
                dtpNgaySinh.Value = (DateTime)r["NGAYSINH"];
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Value = DateTime.Today;
                dtpNgaySinh.Checked = false;
            }
            NapLopCungCoSo(lop != null ? Chuoi(lop["MACS"]) : maCoSo);
            cmbLop.SelectedValue = r != null ? Chuoi(r["MALOP"]) : (lop != null ? Chuoi(lop["MALOP"]) : "");

            bool sua = coQuyenSua && r != null;
            txtMaSV.ReadOnly = true;
            txtHo.ReadOnly = txtTen.ReadOnly = txtDiaChi.ReadOnly = !sua;
            dtpNgaySinh.Enabled = cmbLop.Enabled = sua;
            btnLuu.Text = "Cập nhật";
            btnLuu.Enabled = sua;
            btnXoa.Enabled = sua;
        }

        // Thêm: xóa trắng khung để nhập sinh viên mới vào lớp đang chọn
        private void btnThem_Click(object sender, EventArgs e)
        {
            DataRow lop = LopDangChon;
            if (lop == null) { MessageBox.Show("Hãy chọn lớp trước khi thêm sinh viên.", "Thông báo"); return; }
            cheDoThem = true;
            dgvSinhVien.ClearSelection();
            btnXoa.Enabled = false;
            txtMaSV.Clear(); txtHo.Clear(); txtTen.Clear(); txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            dtpNgaySinh.Checked = false;
            NapLopCungCoSo(Chuoi(lop["MACS"]));
            cmbLop.SelectedValue = Chuoi(lop["MALOP"]);
            txtMaSV.ReadOnly = txtHo.ReadOnly = txtTen.ReadOnly = txtDiaChi.ReadOnly = false;
            dtpNgaySinh.Enabled = cmbLop.Enabled = true;
            btnLuu.Text = "Thêm mới";
            btnLuu.Enabled = true;
            txtMaSV.Focus();
        }

        // Enter -> sang ô kế tiếp; Enter ở Địa chỉ -> bấm "Thêm mới" / "Cập nhật"
        private void txtChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (sender == txtDiaChi) { if (btnLuu.Enabled) btnLuu.PerformClick(); }
            else SelectNextControl((Control)sender, true, true, true, true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            if (cheDoThem) ThemMoi();
            else CapNhat();
        }

        private SinhVien DocKhung()
        {
            return new SinhVien
            {
                MaSV = txtMaSV.Text.Trim().ToUpper(),
                Ho = txtHo.Text.Trim(),
                Ten = txtTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                MaLop = cmbLop.SelectedValue as string ?? "",
                NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null
            };
        }

        private static SinhVien TuDong(DataRow r)
        {
            return new SinhVien
            {
                MaSV = Chuoi(r["MASV"]), Ho = Chuoi(r["HO"]), Ten = Chuoi(r["TEN"]), DiaChi = Chuoi(r["DIACHI"]),
                MaLop = Chuoi(r["MALOP"]),
                NgaySinh = r["NGAYSINH"] == DBNull.Value ? (DateTime?)null : (DateTime)r["NGAYSINH"]
            };
        }

        private void ThemMoi()
        {
            DataRow lop = LopDangChon;
            SinhVien sv = DocKhung();
            if (!KiemTra(sv, true)) return;
            // Lớp phải cùng cơ sở với lớp đang chọn (COSO: luôn là cơ sở của mình)
            if (lop == null || MaCoSoCuaLop(sv.MaLop) != Chuoi(lop["MACS"])) { MessageBox.Show("Hãy chọn lớp hợp lệ.", "Thông báo"); return; }
            string server = ServerCuaLop(sv.MaLop);
            if (!ChayLenh(server, SQL_THEM, sv, "Thêm sinh viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Them, SV = sv, Server = server });
            txtTimSV.Clear();
            NapDuLieu(sv.MaLop, sv.MaSV);
            MessageBox.Show("Đã thêm sinh viên " + sv.MaSV + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CapNhat()
        {
            DataRow r = SVDangChon;
            if (r == null) return;
            SinhVien cu = TuDong(r), moi = DocKhung();
            moi.MaSV = cu.MaSV;
            if (moi.Ho == cu.Ho && moi.Ten == cu.Ten && moi.DiaChi == cu.DiaChi && moi.MaLop == cu.MaLop
                && moi.NgaySinh == cu.NgaySinh)
            {
                MessageBox.Show("Thông tin sinh viên không thay đổi.", "Thông báo");
                return;
            }
            if (!KiemTra(moi, false)) return;
            if (MaCoSoCuaLop(moi.MaLop) != MaCoSoCuaLop(cu.MaLop))
            {
                MessageBox.Show("Không chuyển sinh viên sang lớp của cơ sở khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string server = Chuoi(r["SERVER"]);
            if (!ChayLenh(server, SQL_SUA, moi, "Cập nhật sinh viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Sua, SV = cu, Server = server });
            NapDuLieu(moi.MaLop, moi.MaSV);
            MessageBox.Show("Đã cập nhật sinh viên " + moi.MaSV + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        // Phím Delete trên bảng sinh viên = bấm nút "Xóa SV"
        private void dgvSinhVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || !btnXoa.Enabled) return;
            e.Handled = true;
            btnXoa_Click(btnXoa, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = SVDangChon;
            if (r == null || cheDoThem) { MessageBox.Show("Hãy chọn sinh viên cần xóa trong danh sách.", "Thông báo"); return; }
            SinhVien sv = TuDong(r);
            string server = Chuoi(r["SERVER"]);
            if (!KiemTraXoaDuoc(server, sv.MaSV)) return;
            if (MessageBox.Show("Xóa sinh viên " + sv.MaSV + " - " + (sv.Ho + " " + sv.Ten).Trim() + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!ChayLenh(server, SQL_XOA, sv, "Xóa sinh viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Xoa, SV = sv, Server = server });
            NapDuLieu(sv.MaLop, null);
        }

        // Sinh viên đã có bảng điểm thì không xóa được (kiểm tra ở cơ sở chứa SV và trên SERVER0)
        private bool KiemTraXoaDuoc(string server, string masv)
        {
            try
            {
                int n;
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.BANGDIEM WHERE MASV = @ma", cn))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 8).Value = masv;
                    n = Convert.ToInt32(cmd.ExecuteScalar());
                }
                if (n == 0)
                    using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                    {
                        c0.Open();
                        if (DaTonTai(c0, "MASV_DUNG", masv)) n = 1;
                    }
                if (n > 0)
                {
                    MessageBox.Show("Sinh viên " + masv + " đã có bảng điểm, không xóa được.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kiểm tra dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ===================== PHỤC HỒI =====================
        private static string MoTa(ThaoTac t)
        {
            switch (t.Loai)
            {
                case Loai.Them: return "thêm sinh viên " + t.SV.MaSV;
                case Loai.Xoa: return "xóa sinh viên " + t.SV.MaSV;
                default: return "sửa sinh viên " + t.SV.MaSV;
            }
        }

        // Hoàn tác thao tác gần nhất bằng lệnh ngược lại
        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            if (nganXep.Count == 0) return;
            ThaoTac t = nganXep.Peek();
            if (MessageBox.Show("Hoàn tác " + MoTa(t) + "?", "Phục hồi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool ok = false;
            string chonSV = t.SV.MaSV;
            switch (t.Loai)
            {
                case Loai.Them: // đã thêm -> xóa lại
                    ok = KiemTraXoaDuoc(t.Server, t.SV.MaSV) && ChayLenh(t.Server, SQL_XOA, t.SV, "Phục hồi");
                    chonSV = null;
                    break;
                case Loai.Xoa: // đã xóa -> thêm lại đúng dòng cũ (khóa chính ở server sẽ chặn nếu trùng)
                    ok = ChayLenh(t.Server, SQL_THEM, t.SV, "Phục hồi");
                    break;
                case Loai.Sua: // đã sửa -> trả lại giá trị cũ
                    ok = ChayLenh(t.Server, SQL_SUA, t.SV, "Phục hồi");
                    break;
            }
            if (!ok) return; // giữ lại trong ngăn xếp để thử lại sau
            nganXep.Pop();
            NapDuLieu(t.SV.MaLop, chonSV);
        }

        // ===================== KIỂM TRA + CHẠY LỆNH =====================
        private bool KiemTra(SinhVien sv, bool laThem)
        {
            List<string> loi = new List<string>();
            if (laThem)
            {
                if (sv.MaSV.Length == 0) loi.Add("Chưa nhập mã sinh viên.");
                else if (sv.MaSV.Length > 8 || sv.MaSV.Contains(" ")) loi.Add("Mã sinh viên tối đa 8 ký tự, không có khoảng trắng.");
                else if (dtSV.Rows.Cast<DataRow>().Any(r => string.Equals(Chuoi(r["MASV"]), sv.MaSV, StringComparison.OrdinalIgnoreCase)))
                    loi.Add("Mã sinh viên '" + sv.MaSV + "' đã có trong danh sách.");
            }
            if (sv.Ho.Length == 0) loi.Add("Chưa nhập họ.");
            else if (sv.Ho.Length > 40) loi.Add("Họ tối đa 40 ký tự.");
            if (sv.Ten.Length == 0) loi.Add("Chưa nhập tên.");
            else if (sv.Ten.Length > 10) loi.Add("Tên tối đa 10 ký tự.");
            if (sv.DiaChi.Length > 200) loi.Add("Địa chỉ tối đa 200 ký tự.");
            if (sv.NgaySinh.HasValue && sv.NgaySinh.Value > DateTime.Today) loi.Add("Ngày sinh không được sau hôm nay.");
            if (sv.MaLop.Length == 0) loi.Add("Chưa chọn lớp.");
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi), "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!laThem) return true;

            // Trùng mã với cơ sở khác: kiểm tra trên SERVER0 (sp_KiemTraMaTonTai)
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (DaTonTai(c0, "MASV", sv.MaSV))
                    {
                        MessageBox.Show("Mã sinh viên '" + sv.MaSV + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).",
                            "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kiểm tra được trùng mã trên server gốc:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private const string SQL_THEM =
            "INSERT INTO dbo.SINHVIEN (MASV, HO, TEN, NGAYSINH, DIACHI, MALOP) VALUES (@MASV, @HO, @TEN, @NGAYSINH, @DIACHI, @MALOP)";
        private const string SQL_SUA =
            "UPDATE dbo.SINHVIEN SET HO = @HO, TEN = @TEN, NGAYSINH = @NGAYSINH, DIACHI = @DIACHI, MALOP = @MALOP WHERE MASV = @MASV";
        private const string SQL_XOA = "DELETE FROM dbo.SINHVIEN WHERE MASV = @MASV";

        // Chạy 1 lệnh INSERT / UPDATE / DELETE trên SINHVIEN ở server phân mảnh chứa sinh viên
        private bool ChayLenh(string server, string sql, SinhVien sv, string tenThaoTac)
        {
            try
            {
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@MASV", SqlDbType.Char, 8).Value = sv.MaSV;
                    if (sql != SQL_XOA)
                    {
                        cmd.Parameters.Add("@HO", SqlDbType.VarChar, 40).Value = sv.Ho;
                        cmd.Parameters.Add("@TEN", SqlDbType.VarChar, 10).Value = sv.Ten;
                        cmd.Parameters.Add("@NGAYSINH", SqlDbType.DateTime).Value = (object)sv.NgaySinh ?? DBNull.Value;
                        cmd.Parameters.Add("@DIACHI", SqlDbType.VarChar, 200).Value = sv.DiaChi.Length > 0 ? (object)sv.DiaChi : DBNull.Value;
                        cmd.Parameters.Add("@MALOP", SqlDbType.Char, 8).Value = sv.MaLop;
                    }
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show(tenThaoTac + " không thành công: sinh viên " + sv.MaSV + " không còn trong CSDL.\nHãy bấm Làm mới.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(tenThaoTac + " thất bại:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ===================== LÀM MỚI =====================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapDuLieu(LopDangChon != null ? Chuoi(LopDangChon["MALOP"]) : null,
                      SVDangChon != null ? Chuoi(SVDangChon["MASV"]) : null);
        }
    }
}
