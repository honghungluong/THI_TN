using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // NHẬP LỚP: danh sách lớp + tìm theo tên lớp, lọc theo khoa (giống FormKhoa).
    //   TRUONG    : CHỈ XEM lớp của cơ sở đang chọn trên thanh "Cơ sở" của FormMain
    //               (đổi cơ sở -> FormMain gọi NapLai() để đọc lại từ server mới).
    //   COSO      : lớp của cơ sở mình; chỉ chọn được khoa thuộc cơ sở mình.
    //   GIANGVIEN : chỉ xem.  (Chỉ COSO được thêm / sửa / xóa lớp.)
    // Nhập qua khung "Thông tin lớp"; mỗi thao tác ghi NGAY vào CSDL ở server của cơ sở chứa lớp:
    //   Thêm      : xóa trắng khung để nhập lớp mới -> bấm "Thêm mới" để lưu
    //   Chọn dòng : nút đổi thành "Cập nhật" -> sửa tên lớp / đổi sang khoa khác CÙNG cơ sở
    //   Xóa       : xóa ngay lớp đang chọn (không xóa được nếu còn sinh viên / đã đăng ký thi)
    //   Phục hồi  : hoàn tác thao tác gần nhất đã làm trong form (chạy lệnh ngược lại)
    public partial class FormLop : Form
    {
        private const string TAT_CA = "";
        private DataTable dtLop, dtKhoa, dtCoSo;   // dtCoSo: MACS, TENCS, SERVER
        private bool coQuyenSua, laTruong;
        private string maCoSo = "", tenCoSo = "";
        private bool cheDoThem;   // true: khung đang nhập lớp mới
        private bool dangNap;

        // ===== Ngăn xếp Phục hồi: các thao tác đã ghi vào CSDL =====
        private enum Loai { Them, Xoa, Sua }

        private class ThaoTac
        {
            public Loai Loai;
            public string MaLop;
            public string TenLop;    // Xóa: tên lúc xóa; Sửa: tên cũ
            public string MaKhoa;    // Xóa: khoa lúc xóa; Sửa: khoa cũ
            public string Server;    // server phân mảnh chứa lớp
        }

        private readonly Stack<ThaoTac> nganXep = new Stack<ThaoTac>();

        public FormLop()
        {
            InitializeComponent();
        }

        private void FormLop_Load(object sender, EventArgs e)
        {
            laTruong = Program.mGroup == "TRUONG";
            coQuyenSua = Program.mGroup == "COSO"; // TRUONG chỉ xem lớp (của mọi cơ sở)
            dgvLop.ReadOnly = true; // nhập liệu qua khung Thông tin lớp
            btnThem.Enabled = coQuyenSua;
            colTENCS.Visible = false; // mỗi lần chỉ hiện lớp của 1 cơ sở
            if (laTruong)
            {
                // TRUONG chỉ xem: ẩn hẳn các nút sửa (code phía sau chỉ đổi Enabled/Text, không bật Visible lại)
                btnThem.Visible = btnPhucHoi.Visible = sep1.Visible = false;
                btnLuu.Visible = false;
                pnlNutLuoi.Visible = false; // nút Xóa lớp; phím Delete cũng không chạy vì btnXoa luôn bị tắt
            }

            bdsLop.CurrentChanged += (s, a) => { if (!dangNap) HienThiChiTiet(); };
            NapDuLieu(null);
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu(string chonMaLop)
        {
            dangNap = true;
            dtCoSo = new DataTable("COSO");
            foreach (string c in new[] { "MACS", "TENCS", "SERVER" }) dtCoSo.Columns.Add(c);
            dtKhoa = new DataTable("KHOA");
            foreach (string c in new[] { "MAKH", "TENKH", "MACS" }) dtKhoa.Columns.Add(c);
            dtLop = new DataTable("LOP");
            foreach (string c in new[] { "MALOP", "TENLOP", "MAKH", "TENKH", "MACS", "TENCS", "SERVER" }) dtLop.Columns.Add(c);

            // Mọi nhóm: chỉ server đang kết nối (TRUONG chọn cơ sở trên thanh "Cơ sở" của FormMain)
            List<string> dsServer = new List<string> { Program.servername };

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
                            "SELECT RTRIM(MAKH), TENKH, RTRIM(MACS) FROM dbo.KHOA ORDER BY MAKH", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            while (rd.Read())
                                dtKhoa.Rows.Add(rd.GetString(0), rd.GetString(1), rd.GetString(2));
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT RTRIM(L.MALOP), RTRIM(L.TENLOP), RTRIM(L.MAKH), K.TENKH, RTRIM(K.MACS) " +
                            "FROM dbo.LOP L JOIN dbo.KHOA K ON K.MAKH = L.MAKH ORDER BY L.MALOP", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            while (rd.Read())
                                dtLop.Rows.Add(rd.GetString(0), rd.GetString(1), rd.GetString(2), rd.GetString(3),
                                               rd.GetString(4), tencs, server);
                    }
                }
                catch (SqlException ex)
                {
                    loi.Add(server + ": " + ex.Message);
                }
            }
            dtLop.AcceptChanges();
            if (dtCoSo.Rows.Count > 0)
            {
                maCoSo = Chuoi(dtCoSo.Rows[0]["MACS"]);
                tenCoSo = Chuoi(dtCoSo.Rows[0]["TENCS"]);
            }
            lblCoSo.Text = "Cơ sở: " + maCoSo + " - " + tenCoSo;
            DatTieuDe();

            // Lọc theo khoa: "(Tất cả)" + các khoa đang hiển thị
            string khoaDangChon = cmbLocKhoa.SelectedValue as string;
            DataTable dtLoc = new DataTable();
            dtLoc.Columns.Add("MAKH"); dtLoc.Columns.Add("TEN");
            dtLoc.Rows.Add(TAT_CA, "(Tất cả)");
            foreach (DataRow k in dtKhoa.Select(null, "MACS, MAKH"))
                dtLoc.Rows.Add(k["MAKH"], Chuoi(k["TENKH"]));
            cmbLocKhoa.DisplayMember = "TEN";
            cmbLocKhoa.ValueMember = "MAKH";
            cmbLocKhoa.DataSource = dtLoc;
            cmbLocKhoa.SelectedValue = khoaDangChon ?? TAT_CA;
            if (cmbLocKhoa.SelectedIndex < 0) cmbLocKhoa.SelectedIndex = 0;

            cmbCoSo.DisplayMember = "TENCS";
            cmbCoSo.ValueMember = "MACS";
            cmbCoSo.DataSource = dtCoSo;

            ThemCotTimKiem(dtLop, "TENLOP", "TIM");
            bdsLop.DataSource = dtLop;
            // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
            dgvLop.DataSource = bdsLop;
            bdsLop.Sort = "MACS, MALOP";
            dangNap = false;
            Loc_Changed(null, EventArgs.Empty);
            if (chonMaLop != null)
            {
                int i = bdsLop.Find("MALOP", chonMaLop);
                if (i >= 0) bdsLop.Position = i;
            }
            HienThiChiTiet();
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

        private string ServerCuaCoSo(string macs)
        {
            foreach (DataRow r in dtCoSo.Rows)
                if (Chuoi(r["MACS"]) == macs) return Chuoi(r["SERVER"]);
            return Program.servername;
        }

        private void DatTieuDe()
        {
            switch (Program.mGroup)
            {
                case "TRUONG":
                    lblTieuDe.Text = "DANH SÁCH LỚP" + (tenCoSo.Length > 0 ? " - " + tenCoSo.Trim().ToUpper() : "") + " (CHỈ XEM)";
                    break;
                case "COSO":
                    lblTieuDe.Text = tenCoSo.Length > 0 ? "QUẢN LÝ LỚP - " + tenCoSo.Trim().ToUpper() : "QUẢN LÝ LỚP";
                    break;
                default:
                    lblTieuDe.Text = "NHẬP LỚP (CHỈ XEM)";
                    break;
            }
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnPhucHoi.ToolTipText = nganXep.Count > 0 ? "Hoàn tác: " + MoTa(nganXep.Peek()) : "";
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

        // ===================== KHUNG THÔNG TIN LỚP =====================
        private DataRow DongDangChon => (bdsLop.Current as DataRowView)?.Row;

        // Cơ sở đổi -> combobox Khoa chỉ còn các khoa của cơ sở đó
        private void cmbCoSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapKhoaTheoCoSo(cmbCoSo.SelectedValue as string);
        }

        private void NapKhoaTheoCoSo(string macs)
        {
            if (dtKhoa == null) return;
            DataView dv = new DataView(dtKhoa, "MACS = '" + (macs ?? "").Replace("'", "''") + "'", "MAKH",
                DataViewRowState.CurrentRows);
            cmbKhoa.DisplayMember = "TENKH";
            cmbKhoa.ValueMember = "MAKH";
            cmbKhoa.DataSource = dv;
        }

        // Hiện lớp đang chọn; nút lưu thành "Cập nhật" (sửa tên lớp / đổi khoa trong cùng cơ sở)
        private void HienThiChiTiet()
        {
            cheDoThem = false;
            DataRow r = DongDangChon;
            txtMaLop.Text = r != null ? Chuoi(r["MALOP"]) : "";
            txtTenLop.Text = r != null ? Chuoi(r["TENLOP"]) : "";
            if (r != null)
            {
                cmbCoSo.SelectedValue = Chuoi(r["MACS"]);
                NapKhoaTheoCoSo(Chuoi(r["MACS"]));
                cmbKhoa.SelectedValue = Chuoi(r["MAKH"]);
            }
            cmbCoSo.Enabled = false; // không hỗ trợ chuyển lớp sang cơ sở khác
            txtMaLop.ReadOnly = true;
            txtTenLop.ReadOnly = !(coQuyenSua && r != null);
            cmbKhoa.Enabled = coQuyenSua && r != null;
            btnLuu.Text = "Cập nhật";
            btnLuu.Enabled = coQuyenSua && r != null;
            btnXoa.Enabled = coQuyenSua && r != null;
        }

        // Thêm: xóa trắng khung để nhập lớp mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDoThem = true;
            dgvLop.ClearSelection();
            btnXoa.Enabled = false;
            txtMaLop.Clear();
            txtTenLop.Clear();

            // Mặc định theo khoa đang lọc (nếu có), không thì cơ sở đầu tiên
            string khoaLoc = cmbLocKhoa.SelectedValue as string;
            DataRow kLoc = string.IsNullOrEmpty(khoaLoc) ? null
                : dtKhoa.Rows.Cast<DataRow>().FirstOrDefault(k => Chuoi(k["MAKH"]) == khoaLoc);
            if (kLoc != null) cmbCoSo.SelectedValue = Chuoi(kLoc["MACS"]);
            else if (cmbCoSo.Items.Count > 0 && cmbCoSo.SelectedIndex < 0) cmbCoSo.SelectedIndex = 0;
            NapKhoaTheoCoSo(cmbCoSo.SelectedValue as string);
            if (kLoc != null) cmbKhoa.SelectedValue = khoaLoc;

            // TRUONG chọn cơ sở; COSO: cố định cơ sở của mình
            cmbCoSo.Enabled = laTruong && cmbCoSo.Items.Count > 1;
            cmbKhoa.Enabled = true;
            txtMaLop.ReadOnly = false;
            txtTenLop.ReadOnly = false;
            btnLuu.Text = "Thêm mới";
            btnLuu.Enabled = true;
            txtMaLop.Focus();
        }

        // Enter ở Mã lớp -> sang Tên lớp; Enter ở Tên lớp -> bấm "Thêm mới" / "Cập nhật"
        private void txtChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (sender == txtMaLop) txtTenLop.Focus();
            else if (btnLuu.Enabled) btnLuu.PerformClick();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            if (cheDoThem) ThemMoi();
            else CapNhat();
        }

        // Khoa được chọn phải thuộc cơ sở được chọn (COSO: luôn là cơ sở của mình)
        private bool KhoaHopLe(string makh, string macs)
        {
            if (makh.Length == 0)
            {
                MessageBox.Show("Hãy chọn khoa cho lớp.", "Thông báo");
                cmbKhoa.Focus();
                return false;
            }
            if (!dtKhoa.Rows.Cast<DataRow>().Any(k => Chuoi(k["MAKH"]) == makh && Chuoi(k["MACS"]) == macs))
            {
                MessageBox.Show("Khoa " + makh + " không thuộc cơ sở " + macs + ".", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ThemMoi()
        {
            string ma = txtMaLop.Text.Trim().ToUpper(), ten = txtTenLop.Text.Trim();
            string macs = cmbCoSo.SelectedValue as string ?? maCoSo;
            if (!laTruong) macs = maCoSo;
            string makh = cmbKhoa.SelectedValue as string ?? "";
            if (!KiemTra(ma, ten, true)) return;
            if (!KhoaHopLe(makh, macs)) return;
            string server = ServerCuaCoSo(macs);
            if (!ChayLenh(server, "INSERT INTO dbo.LOP (MALOP, TENLOP, MAKH) VALUES (@MALOP, @TENLOP, @MAKH)",
                    ma, ten, makh, "Thêm lớp"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Them, MaLop = ma, Server = server });
            txtTim.Clear();
            NapDuLieu(ma);
            MessageBox.Show("Đã thêm lớp " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CapNhat()
        {
            DataRow r = DongDangChon;
            if (r == null) return;
            string ma = Chuoi(r["MALOP"]), tenCu = Chuoi(r["TENLOP"]), khoaCu = Chuoi(r["MAKH"]);
            string ten = txtTenLop.Text.Trim(), makh = cmbKhoa.SelectedValue as string ?? "";
            if (ten == tenCu && makh == khoaCu)
            {
                MessageBox.Show("Thông tin lớp không thay đổi.", "Thông báo");
                return;
            }
            if (!KiemTra(ma, ten, false)) return;
            if (!KhoaHopLe(makh, Chuoi(r["MACS"]))) return; // chỉ đổi sang khoa cùng cơ sở
            string server = Chuoi(r["SERVER"]);
            if (!ChayLenh(server, "UPDATE dbo.LOP SET TENLOP = @TENLOP, MAKH = @MAKH WHERE MALOP = @MALOP",
                    ma, ten, makh, "Cập nhật lớp"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Sua, MaLop = ma, TenLop = tenCu, MaKhoa = khoaCu, Server = server });
            NapDuLieu(ma);
            MessageBox.Show("Đã cập nhật lớp " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        // Phím Delete trên bảng = bấm nút "Xóa lớp"
        private void dgvLop_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || !btnXoa.Enabled) return;
            e.Handled = true;
            btnXoa_Click(btnXoa, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon;
            if (r == null || cheDoThem) { MessageBox.Show("Hãy chọn lớp cần xóa trong danh sách.", "Thông báo"); return; }
            string ma = Chuoi(r["MALOP"]), ten = Chuoi(r["TENLOP"]), makh = Chuoi(r["MAKH"]), server = Chuoi(r["SERVER"]);
            if (!KiemTraXoaDuoc(server, ma)) return;
            if (MessageBox.Show("Xóa lớp " + ma + " - " + ten + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!ChayLenh(server, "DELETE FROM dbo.LOP WHERE MALOP = @MALOP", ma, null, null, "Xóa lớp")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Xoa, MaLop = ma, TenLop = ten, MaKhoa = makh, Server = server });
            NapDuLieu(null);
        }

        // Lớp còn sinh viên hoặc đã được đăng ký thi thì không xóa được
        private bool KiemTraXoaDuoc(string server, string ma)
        {
            try
            {
                if (Dem(server, "SELECT COUNT(*) FROM dbo.SINHVIEN WHERE MALOP = @ma", ma) > 0)
                {
                    MessageBox.Show("Lớp " + ma + " vẫn còn sinh viên, không xóa được.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (Dem(server, "SELECT COUNT(*) FROM dbo.GIAOVIEN_DANGKY WHERE MALOP = @ma", ma) > 0)
                {
                    MessageBox.Show("Lớp " + ma + " đã được đăng ký thi, không xóa được.", "Thông báo",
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
                case Loai.Them: return "thêm lớp " + t.MaLop;
                case Loai.Xoa: return "xóa lớp " + t.MaLop;
                default: return "sửa lớp " + t.MaLop;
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
            string chon = t.MaLop;
            switch (t.Loai)
            {
                case Loai.Them: // đã thêm -> xóa lại
                    ok = KiemTraXoaDuoc(t.Server, t.MaLop)
                         && ChayLenh(t.Server, "DELETE FROM dbo.LOP WHERE MALOP = @MALOP", t.MaLop, null, null, "Phục hồi");
                    chon = null;
                    break;
                case Loai.Xoa: // đã xóa -> thêm lại đúng dòng cũ
                    ok = KiemTraTrungHeThong(t.MaLop, t.TenLop, true)
                         && ChayLenh(t.Server, "INSERT INTO dbo.LOP (MALOP, TENLOP, MAKH) VALUES (@MALOP, @TENLOP, @MAKH)",
                                     t.MaLop, t.TenLop, t.MaKhoa, "Phục hồi");
                    break;
                case Loai.Sua: // đã sửa -> trả lại tên và khoa cũ
                    ok = KiemTraTrungHeThong(t.MaLop, t.TenLop, false)
                         && ChayLenh(t.Server, "UPDATE dbo.LOP SET TENLOP = @TENLOP, MAKH = @MAKH WHERE MALOP = @MALOP",
                                     t.MaLop, t.TenLop, t.MaKhoa, "Phục hồi");
                    break;
            }
            if (!ok) return; // giữ lại trong ngăn xếp để thử lại sau
            nganXep.Pop();
            NapDuLieu(chon);
        }

        // ===================== KIỂM TRA + CHẠY LỆNH =====================
        private bool KiemTra(string ma, string ten, bool laThem)
        {
            List<string> loi = new List<string>();
            if (laThem)
            {
                if (ma.Length == 0) loi.Add("Chưa nhập mã lớp.");
                else if (ma.Length > 8 || ma.Contains(" ")) loi.Add("Mã lớp tối đa 8 ký tự, không có khoảng trắng.");
            }
            if (ten.Length == 0) loi.Add("Chưa nhập tên lớp.");
            else if (ten.Length > 40) loi.Add("Tên lớp tối đa 40 ký tự.");

            // Trùng trong danh sách đang có
            foreach (DataRow r in dtLop.Rows)
            {
                if (laThem && string.Equals(Chuoi(r["MALOP"]), ma, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Mã lớp '" + ma + "' đã có trong danh sách.");
                if (!string.Equals(Chuoi(r["MALOP"]), ma, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(Chuoi(r["TENLOP"]), ten, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Tên lớp '" + ten + "' đã có trong danh sách.");
            }
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Distinct()), "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (laThem && (ma.Length == 0 || loi[0].StartsWith("Mã")) ? txtMaLop : txtTenLop).Focus();
                return false;
            }
            return KiemTraTrungHeThong(ma, ten, laThem);
        }

        // Trùng với cơ sở khác: kiểm tra trên SERVER0 (sp_KiemTraMaTonTai)
        private bool KiemTraTrungHeThong(string ma, string ten, bool kiemTraMa)
        {
            List<string> loi = new List<string>();
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (kiemTraMa && DaTonTai(c0, "MALOP", ma))
                        loi.Add("Mã lớp '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                    if (DaTonTai(c0, "TENLOP", ten, ma))
                        loi.Add("Tên lớp '" + ten + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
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
                MessageBox.Show(string.Join("\n", loi), "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private static int Dem(string server, string sql, string ma)
        {
            using (SqlConnection cn = MoKetNoi(server))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.Char, 8).Value = ma;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Chạy 1 lệnh INSERT / UPDATE / DELETE trên LOP ở server phân mảnh chứa lớp (tham số @MALOP, @TENLOP, @MAKH)
        private bool ChayLenh(string server, string sql, string ma, string ten, string makh, string tenThaoTac)
        {
            try
            {
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@MALOP", SqlDbType.Char, 8).Value = ma;
                    if (sql.Contains("@TENLOP")) cmd.Parameters.Add("@TENLOP", SqlDbType.VarChar, 40).Value = ten;
                    if (sql.Contains("@MAKH")) cmd.Parameters.Add("@MAKH", SqlDbType.NChar, 8).Value = makh;
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show(tenThaoTac + " không thành công: lớp " + ma + " không còn trong CSDL.\nHãy bấm Làm mới.",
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
            NapDuLieu(DongDangChon != null ? Chuoi(DongDangChon["MALOP"]) : null);
        }
    }
}
