﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // NHẬP GIẢNG VIÊN: danh sách giảng viên + tìm theo họ tên, lọc theo khoa (giống FormLop).
    //   TRUONG    : CHỈ XEM giảng viên của cơ sở đang chọn trên thanh "Cơ sở" của FormMain
    //               (đổi cơ sở -> FormMain gọi NapLai() để đọc lại từ server mới).
    //   COSO      : THÊM / SỬA / XÓA giảng viên của cơ sở mình; chỉ chọn được khoa thuộc cơ sở mình.
    //   GIANGVIEN : không thấy menu Danh mục.
    // Bảng GIAOVIEN được nhân bản đủ về mọi site, nên chỉ hiện giảng viên có MAKH thuộc khoa của
    // cơ sở đang kết nối (TR001 và nhân viên cơ sở CSnxx có MAKH = NULL nên không hiện, không sửa được).
    // Mỗi thao tác ghi NGAY vào CSDL ở server đang kết nối, sau đó merge về SERVER0 và cơ sở kia:
    //   Thêm      : xóa trắng khung để nhập giảng viên mới -> bấm "Thêm mới" để lưu
    //   Chọn dòng : nút đổi thành "Cập nhật" -> sửa họ, tên, địa chỉ / đổi sang khoa khác CÙNG cơ sở
    //   Xóa       : xóa ngay giảng viên đang chọn (không xóa được nếu đã soạn câu hỏi / đăng ký thi
    //               hoặc còn tài khoản đăng nhập)
    //   Phục hồi  : hoàn tác thao tác gần nhất đã làm trong form (chạy lệnh ngược lại)
    public partial class FormGiangVien : Form
    {
        private const string TAT_CA = "";
        private DataTable dtGV, dtKhoa;
        private bool coQuyenSua;
        private string maCoSo = "", tenCoSo = "";
        private bool cheDoThem;   // true: khung đang nhập giảng viên mới
        private bool dangNap;

        // ===== Ngăn xếp Phục hồi: các thao tác đã ghi vào CSDL =====
        private enum Loai { Them, Xoa, Sua }

        private class GiangVien
        {
            public string Ma, Ho, Ten, DiaChi, MaKhoa;
        }

        private class ThaoTac
        {
            public Loai Loai;
            public GiangVien Cu;     // Xóa: dòng lúc xóa; Sửa: giá trị cũ; Thêm: chỉ cần Ma
            public string Server;    // server phân mảnh đã ghi
        }

        private readonly Stack<ThaoTac> nganXep = new Stack<ThaoTac>();

        public FormGiangVien()
        {
            InitializeComponent();
        }

        private void FormGiangVien_Load(object sender, EventArgs e)
        {
            coQuyenSua = Program.mGroup == "COSO"; // chỉ COSO được thêm / sửa / xóa giảng viên
            dgvGV.ReadOnly = true; // nhập liệu qua khung Thông tin giảng viên
            btnThem.Enabled = coQuyenSua;
            if (!coQuyenSua)
            {
                // TRUONG chỉ xem: ẩn hẳn các nút sửa (code phía sau chỉ đổi Enabled/Text, không bật Visible lại)
                btnThem.Visible = btnPhucHoi.Visible = sep1.Visible = false;
                btnLuu.Visible = false;
                pnlNutLuoi.Visible = false; // nút Xóa; phím Delete cũng không chạy vì btnXoa luôn bị tắt
            }

            bdsGV.CurrentChanged += (s, a) => { if (!dangNap) HienThiChiTiet(); };
            NapDuLieu(null);
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu(string chonMaGV)
        {
            dangNap = true;
            dtKhoa = new DataTable("KHOA");
            foreach (string c in new[] { "MAKH", "TENKH" }) dtKhoa.Columns.Add(c);
            dtGV = new DataTable("GIAOVIEN");
            foreach (string c in new[] { "MAGV", "HO", "TEN", "HOTEN", "DIACHI", "MAKH", "TENKH" }) dtGV.Columns.Add(c);

            string loi = null;
            try
            {
                using (SqlConnection cn = MoKetNoi(Program.servername))
                {
                    // bảng COSO ở mỗi site chỉ có cơ sở của site đó
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 RTRIM(MACS), TENCS FROM dbo.COSO", cn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                        if (rd.Read()) { maCoSo = rd.GetString(0); tenCoSo = rd.GetString(1); }
                    using (SqlCommand cmd = new SqlCommand("SELECT RTRIM(MAKH), TENKH FROM dbo.KHOA ORDER BY MAKH", cn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                        while (rd.Read()) dtKhoa.Rows.Add(rd.GetString(0), rd.GetString(1));
                    // KHOA ở mỗi site đã lọc theo cơ sở -> JOIN KHOA = giảng viên của cơ sở này
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT RTRIM(G.MAGV), RTRIM(ISNULL(G.HO, '')), RTRIM(ISNULL(G.TEN, '')), " +
                        "RTRIM(ISNULL(G.DIACHI, '')), RTRIM(G.MAKH), K.TENKH " +
                        "FROM dbo.GIAOVIEN G JOIN dbo.KHOA K ON K.MAKH = G.MAKH ORDER BY G.MAGV", cn))
                    using (SqlDataReader rd = cmd.ExecuteReader())
                        while (rd.Read())
                        {
                            string ho = rd.GetString(1), ten = rd.GetString(2);
                            dtGV.Rows.Add(rd.GetString(0), ho, ten, (ho + " " + ten).Trim(), rd.GetString(3),
                                          rd.GetString(4), rd.GetString(5));
                        }
                }
            }
            catch (SqlException ex)
            {
                loi = ex.Message;
            }
            dtGV.AcceptChanges();
            lblCoSo.Text = "Cơ sở: " + maCoSo + " - " + tenCoSo;
            DatTieuDe();

            // Lọc theo khoa: "(Tất cả)" + các khoa của cơ sở
            string khoaDangChon = cmbLocKhoa.SelectedValue as string;
            DataTable dtLoc = new DataTable();
            dtLoc.Columns.Add("MAKH"); dtLoc.Columns.Add("TEN");
            dtLoc.Rows.Add(TAT_CA, "(Tất cả)");
            foreach (DataRow k in dtKhoa.Rows) dtLoc.Rows.Add(k["MAKH"], Chuoi(k["TENKH"]));
            cmbLocKhoa.DisplayMember = "TEN";
            cmbLocKhoa.ValueMember = "MAKH";
            cmbLocKhoa.DataSource = dtLoc;
            cmbLocKhoa.SelectedValue = khoaDangChon ?? TAT_CA;
            if (cmbLocKhoa.SelectedIndex < 0) cmbLocKhoa.SelectedIndex = 0;

            cmbKhoa.DisplayMember = "TENKH";
            cmbKhoa.ValueMember = "MAKH";
            cmbKhoa.DataSource = dtKhoa;

            ThemCotTimKiem(dtGV, "HOTEN", "TIM");
            bdsGV.DataSource = dtGV;
            // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
            dgvGV.DataSource = bdsGV;
            bdsGV.Sort = "MAGV";
            dangNap = false;
            Loc_Changed(null, EventArgs.Empty);
            if (chonMaGV != null)
            {
                int i = bdsGV.Find("MAGV", chonMaGV);
                if (i >= 0) bdsGV.Position = i;
            }
            HienThiChiTiet();
            CapNhatNut();

            if (loi != null)
                MessageBox.Show("Không đọc được dữ liệu từ server " + Program.servername + ":\n" + loi,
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
            string cs = tenCoSo.Length > 0 ? " - " + tenCoSo.Trim().ToUpper() : "";
            lblTieuDe.Text = coQuyenSua ? "QUẢN LÝ GIẢNG VIÊN" + cs : "DANH SÁCH GIẢNG VIÊN" + cs;
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnPhucHoi.ToolTipText = nganXep.Count > 0 ? "Hoàn tác: " + MoTa(nganXep.Peek()) : "";
        }

        // Tìm theo họ tên (không phân biệt hoa thường / dấu) và lọc theo khoa
        private void Loc_Changed(object sender, EventArgs e)
        {
            if (dangNap || dtGV == null) return;
            List<string> dk = new List<string>();
            string theoTen = LocTheoTen("TIM", txtTim.Text);
            if (theoTen.Length > 0) dk.Add(theoTen);
            string khoa = cmbLocKhoa.SelectedValue as string;
            if (!string.IsNullOrEmpty(khoa)) dk.Add("MAKH = '" + khoa.Replace("'", "''") + "'");
            bdsGV.Filter = string.Join(" AND ", dk);
        }

        // ===================== KHUNG THÔNG TIN GIẢNG VIÊN =====================
        private DataRow DongDangChon => (bdsGV.Current as DataRowView)?.Row;

        private static GiangVien TuDong(DataRow r) => new GiangVien
        {
            Ma = Chuoi(r["MAGV"]), Ho = Chuoi(r["HO"]), Ten = Chuoi(r["TEN"]),
            DiaChi = Chuoi(r["DIACHI"]), MaKhoa = Chuoi(r["MAKH"])
        };

        private GiangVien TuKhung() => new GiangVien
        {
            Ma = txtMaGV.Text.Trim().ToUpper(), Ho = txtHo.Text.Trim().ToUpper(), Ten = txtTen.Text.Trim().ToUpper(),
            DiaChi = txtDiaChi.Text.Trim(), MaKhoa = cmbKhoa.SelectedValue as string ?? ""
        };

        // Hiện giảng viên đang chọn; nút lưu thành "Cập nhật"
        private void HienThiChiTiet()
        {
            cheDoThem = false;
            DataRow r = DongDangChon;
            txtMaGV.Text = r != null ? Chuoi(r["MAGV"]) : "";
            txtHo.Text = r != null ? Chuoi(r["HO"]) : "";
            txtTen.Text = r != null ? Chuoi(r["TEN"]) : "";
            txtDiaChi.Text = r != null ? Chuoi(r["DIACHI"]) : "";
            if (r != null) cmbKhoa.SelectedValue = Chuoi(r["MAKH"]);
            bool sua = coQuyenSua && r != null;
            txtMaGV.ReadOnly = true; // không đổi mã (BODE, GIAOVIEN_DANGKY, login đều dùng MAGV)
            txtHo.ReadOnly = txtTen.ReadOnly = txtDiaChi.ReadOnly = !sua;
            cmbKhoa.Enabled = sua;
            btnLuu.Text = "Cập nhật";
            btnLuu.Enabled = sua;
            btnXoa.Enabled = sua;
        }

        // Thêm: xóa trắng khung để nhập giảng viên mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            cheDoThem = true;
            dgvGV.ClearSelection();
            btnXoa.Enabled = false;
            txtMaGV.Clear();
            txtHo.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();

            // Mặc định theo khoa đang lọc (nếu có)
            string khoaLoc = cmbLocKhoa.SelectedValue as string;
            if (!string.IsNullOrEmpty(khoaLoc)) cmbKhoa.SelectedValue = khoaLoc;
            else if (cmbKhoa.Items.Count > 0 && cmbKhoa.SelectedIndex < 0) cmbKhoa.SelectedIndex = 0;

            cmbKhoa.Enabled = true;
            txtMaGV.ReadOnly = txtHo.ReadOnly = txtTen.ReadOnly = txtDiaChi.ReadOnly = false;
            btnLuu.Text = "Thêm mới";
            btnLuu.Enabled = true;
            txtMaGV.Focus();
        }

        // Enter -> sang ô kế tiếp; Enter ở Địa chỉ -> bấm "Thêm mới" / "Cập nhật"
        private void txtChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (sender == txtMaGV) txtHo.Focus();
            else if (sender == txtHo) txtTen.Focus();
            else if (sender == txtTen) txtDiaChi.Focus();
            else if (btnLuu.Enabled) btnLuu.PerformClick();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            if (cheDoThem) ThemMoi();
            else CapNhat();
        }

        private const string SQL_THEM =
            "INSERT INTO dbo.GIAOVIEN (MAGV, HO, TEN, DIACHI, MAKH) VALUES (@MAGV, @HO, @TEN, @DIACHI, @MAKH)";
        private const string SQL_SUA =
            "UPDATE dbo.GIAOVIEN SET HO = @HO, TEN = @TEN, DIACHI = @DIACHI, MAKH = @MAKH WHERE MAGV = @MAGV";
        private const string SQL_XOA = "DELETE FROM dbo.GIAOVIEN WHERE MAGV = @MAGV";

        private void ThemMoi()
        {
            GiangVien gv = TuKhung();
            if (!KiemTra(gv, true)) return;
            string server = Program.servername;
            if (!ChayLenh(server, SQL_THEM, gv, "Thêm giảng viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Them, Cu = new GiangVien { Ma = gv.Ma }, Server = server });
            txtTim.Clear();
            NapDuLieu(gv.Ma);
            MessageBox.Show("Đã thêm giảng viên " + gv.Ma + ".\nNếu cần đăng nhập, hãy tạo tài khoản ở Hệ thống -> Tạo login.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CapNhat()
        {
            DataRow r = DongDangChon;
            if (r == null) return;
            GiangVien cu = TuDong(r), moi = TuKhung();
            moi.Ma = cu.Ma;
            if (moi.Ho == cu.Ho && moi.Ten == cu.Ten && moi.DiaChi == cu.DiaChi && moi.MaKhoa == cu.MaKhoa)
            {
                MessageBox.Show("Thông tin giảng viên không thay đổi.", "Thông báo");
                return;
            }
            if (!KiemTra(moi, false)) return;
            string server = Program.servername;
            if (!ChayLenh(server, SQL_SUA, moi, "Cập nhật giảng viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Sua, Cu = cu, Server = server });
            NapDuLieu(moi.Ma);
            MessageBox.Show("Đã cập nhật giảng viên " + moi.Ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        // Phím Delete trên bảng = bấm nút "Xóa giảng viên"
        private void dgvGV_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || !btnXoa.Enabled) return;
            e.Handled = true;
            btnXoa_Click(btnXoa, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            DataRow r = DongDangChon;
            if (r == null || cheDoThem) { MessageBox.Show("Hãy chọn giảng viên cần xóa trong danh sách.", "Thông báo"); return; }
            GiangVien gv = TuDong(r);
            string server = Program.servername;
            if (!KiemTraXoaDuoc(server, gv.Ma)) return;
            if (MessageBox.Show("Xóa giảng viên " + gv.Ma + " - " + (gv.Ho + " " + gv.Ten).Trim() + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!ChayLenh(server, SQL_XOA, gv, "Xóa giảng viên")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Xoa, Cu = gv, Server = server });
            NapDuLieu(null);
        }

        // Không xóa giảng viên đã soạn câu hỏi / đăng ký thi (kiểm tra mọi cơ sở trên SERVER0),
        // hoặc còn tài khoản đăng nhập trên cơ sở này (xóa login trước để không còn login "mồ côi")
        private bool KiemTraXoaDuoc(string server, string ma)
        {
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (DaTonTai(c0, "MAGV_DUNG", ma))
                    {
                        MessageBox.Show("Giảng viên " + ma + " đã soạn câu hỏi hoặc đăng ký thi, không xóa được.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM sys.database_principals WHERE [name] = @ma", cn))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.NVarChar, 128).Value = ma;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Giảng viên " + ma + " còn tài khoản đăng nhập trên cơ sở này.\n"
                            + "Hãy xóa tài khoản đăng nhập trước rồi mới xóa giảng viên.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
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
                case Loai.Them: return "thêm giảng viên " + t.Cu.Ma;
                case Loai.Xoa: return "xóa giảng viên " + t.Cu.Ma;
                default: return "sửa giảng viên " + t.Cu.Ma;
            }
        }

        // Hoàn tác thao tác gần nhất bằng lệnh ngược lại
        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua || nganXep.Count == 0) return;
            ThaoTac t = nganXep.Peek();
            if (MessageBox.Show("Hoàn tác " + MoTa(t) + "?", "Phục hồi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bool ok = false;
            string chon = t.Cu.Ma;
            switch (t.Loai)
            {
                case Loai.Them: // đã thêm -> xóa lại
                    ok = KiemTraXoaDuoc(t.Server, t.Cu.Ma) && ChayLenh(t.Server, SQL_XOA, t.Cu, "Phục hồi");
                    chon = null;
                    break;
                case Loai.Xoa: // đã xóa -> thêm lại đúng dòng cũ
                    ok = KiemTraTrungHeThong(t.Cu.Ma) && ChayLenh(t.Server, SQL_THEM, t.Cu, "Phục hồi");
                    break;
                case Loai.Sua: // đã sửa -> trả lại giá trị cũ
                    ok = ChayLenh(t.Server, SQL_SUA, t.Cu, "Phục hồi");
                    break;
            }
            if (!ok) return; // giữ lại trong ngăn xếp để thử lại sau
            nganXep.Pop();
            NapDuLieu(chon);
        }

        // ===================== KIỂM TRA + CHẠY LỆNH =====================
        private bool KiemTra(GiangVien gv, bool laThem)
        {
            List<string> loi = new List<string>();
            Control oLoi = null;
            void Them(string s, Control o) { loi.Add(s); if (oLoi == null) oLoi = o; }

            if (laThem)
            {
                if (gv.Ma.Length == 0) Them("Chưa nhập mã giảng viên.", txtMaGV);
                else if (gv.Ma.Length > 8 || gv.Ma.Contains(" ")) Them("Mã giảng viên tối đa 8 ký tự, không có khoảng trắng.", txtMaGV);
                else if (dtGV.Rows.Cast<DataRow>().Any(r => string.Equals(Chuoi(r["MAGV"]), gv.Ma, StringComparison.OrdinalIgnoreCase)))
                    Them("Mã giảng viên '" + gv.Ma + "' đã có trong danh sách.", txtMaGV);
            }
            if (gv.Ho.Length == 0) Them("Chưa nhập họ.", txtHo);
            else if (gv.Ho.Length > 40) Them("Họ tối đa 40 ký tự.", txtHo);
            if (gv.Ten.Length == 0) Them("Chưa nhập tên.", txtTen);
            else if (gv.Ten.Length > 40) Them("Tên tối đa 40 ký tự.", txtTen);
            if (gv.DiaChi.Length > 50) Them("Địa chỉ tối đa 50 ký tự.", txtDiaChi);
            // Khoa phải thuộc cơ sở đang kết nối (dtKhoa chỉ có khoa của cơ sở này)
            if (gv.MaKhoa.Length == 0 || !dtKhoa.Rows.Cast<DataRow>().Any(k => Chuoi(k["MAKH"]) == gv.MaKhoa))
                Them("Hãy chọn khoa thuộc cơ sở " + maCoSo + ".", cmbKhoa);

            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi), "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oLoi?.Focus();
                return false;
            }
            return !laThem || KiemTraTrungHeThong(gv.Ma);
        }

        // Trùng mã với cơ sở khác (hoặc với TR / nhân viên cơ sở): kiểm tra trên SERVER0 (sp_KiemTraMaTonTai)
        private bool KiemTraTrungHeThong(string ma)
        {
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (DaTonTai(c0, "MAGV", ma))
                    {
                        MessageBox.Show("Mã giảng viên '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).", "Trùng mã",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                return true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kiểm tra được trùng mã trên server gốc:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Chạy 1 lệnh INSERT / UPDATE / DELETE trên GIAOVIEN (tham số @MAGV, @HO, @TEN, @DIACHI, @MAKH)
        private bool ChayLenh(string server, string sql, GiangVien gv, string tenThaoTac)
        {
            try
            {
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@MAGV", SqlDbType.Char, 8).Value = gv.Ma;
                    if (sql.Contains("@HO")) cmd.Parameters.Add("@HO", SqlDbType.VarChar, 40).Value = gv.Ho;
                    if (sql.Contains("@TEN")) cmd.Parameters.Add("@TEN", SqlDbType.VarChar, 40).Value = gv.Ten;
                    if (sql.Contains("@DIACHI"))
                        cmd.Parameters.Add("@DIACHI", SqlDbType.VarChar, 50).Value =
                            string.IsNullOrEmpty(gv.DiaChi) ? (object)DBNull.Value : gv.DiaChi;
                    if (sql.Contains("@MAKH")) cmd.Parameters.Add("@MAKH", SqlDbType.NChar, 8).Value = gv.MaKhoa;
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show(tenThaoTac + " không thành công: giảng viên " + gv.Ma + " không còn trong CSDL.\nHãy bấm Làm mới.",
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
        // FormMain gọi khi TRUONG đổi cơ sở trên thanh "Cơ sở": đọc lại từ server mới
        public void NapLai()
        {
            nganXep.Clear();
            txtTim.Clear();
            cmbLocKhoa.DataSource = null;
            NapDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapDuLieu(DongDangChon != null ? Chuoi(DongDangChon["MAGV"]) : null);
        }
    }
}
