using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // MÔN HỌC: danh sách môn học + tìm theo tên môn (giống FormKhoa / FormLop).
    // MONHOC được nhân bản đầy đủ (không lọc) xuống mọi cơ sở, nên đọc / ghi trên server đang đăng nhập;
    // thay đổi sẽ được merge qua SERVER0 sang cơ sở còn lại.
    //   COSO : Thêm / Sửa / Xóa / Phục hồi.   TRUONG, GIANGVIEN : chỉ xem
    //   (TRUONG xem theo cơ sở chọn trên thanh "Cơ sở" của FormMain; đổi cơ sở -> FormMain gọi NapLai()).
    // Nhập qua khung "Thông tin môn học"; mỗi thao tác ghi NGAY vào CSDL:
    //   Thêm      : xóa trắng khung để nhập môn mới -> bấm "Thêm mới" để lưu
    //   Chọn dòng : nút đổi thành "Cập nhật" -> sửa tên môn và lưu
    //   Xóa       : xóa ngay môn đang chọn (không xóa được nếu đã có bộ đề / đăng ký thi / bảng điểm)
    //   Phục hồi  : hoàn tác thao tác gần nhất đã làm trong form (chạy lệnh ngược lại)
    public partial class FormMonHoc : Form
    {
        private DataTable dtMonHoc;
        private bool coQuyenSua;
        private bool cheDoThem;   // true: khung đang nhập môn mới

        // ===== Ngăn xếp Phục hồi: các thao tác đã ghi vào CSDL =====
        private enum Loai { Them, Xoa, Sua }

        private class ThaoTac
        {
            public Loai Loai;
            public string MaMon;
            public string TenMon;    // Xóa: tên lúc xóa; Sửa: tên cũ
        }

        private readonly Stack<ThaoTac> nganXep = new Stack<ThaoTac>();

        public FormMonHoc()
        {
            InitializeComponent();
        }

        private void FormMonHoc_Load(object sender, EventArgs e)
        {
            coQuyenSua = Program.mGroup == "COSO"; // TRUONG, GIANGVIEN chỉ xem môn học
            dgvMonHoc.ReadOnly = true; // nhập liệu qua khung Thông tin môn học
            btnThem.Enabled = coQuyenSua;
            if (Program.mGroup == "TRUONG")
            {
                // TRUONG chỉ xem: ẩn hẳn các nút sửa (code phía sau chỉ đổi Enabled/Text, không bật Visible lại)
                btnThem.Visible = btnPhucHoi.Visible = sep1.Visible = false;
                btnLuu.Visible = false;
                pnlNutLuoi.Visible = false; // nút Xóa môn; phím Delete cũng không chạy vì btnXoa luôn bị tắt
            }

            bdsMonHoc.CurrentChanged += (s, a) => HienThiChiTiet();
            NapDuLieu(null);
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu(string chonMaMon)
        {
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
                // Tên cơ sở của server đang kết nối (bảng COSO ở mỗi site chỉ có cơ sở của nó)
                string tenCoSo = "";
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 TENCS FROM dbo.COSO", Program.conn))
                    tenCoSo = Chuoi(cmd.ExecuteScalar());
                string cs = tenCoSo.Length > 0 ? " - " + tenCoSo.ToUpper() : "";
                lblTieuDe.Text = coQuyenSua ? "QUẢN LÝ MÔN HỌC" + cs : "MÔN HỌC" + cs + " (CHỈ XEM)";

                dtMonHoc = new DataTable("MONHOC");
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT RTRIM(MAMH) AS MAMH, RTRIM(TENMH) AS TENMH FROM dbo.MONHOC ORDER BY MAMH", Program.conn))
                    da.Fill(dtMonHoc);
                ThemCotTimKiem(dtMonHoc, "TENMH", "TIM");

                bdsMonHoc.DataSource = dtMonHoc;
                // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
                dgvMonHoc.DataSource = bdsMonHoc;
                Loc_Changed(null, EventArgs.Empty);
                if (chonMaMon != null)
                {
                    int i = bdsMonHoc.Find("MAMH", chonMaMon);
                    if (i >= 0) bdsMonHoc.Position = i;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            HienThiChiTiet();
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnPhucHoi.ToolTipText = nganXep.Count > 0 ? "Hoàn tác: " + MoTa(nganXep.Peek()) : "";
        }

        // Tìm kiếm: lọc ngay khi gõ, không phân biệt hoa thường / dấu
        private void Loc_Changed(object sender, EventArgs e)
        {
            bdsMonHoc.Filter = LocTheoTen("TIM", txtTim.Text);
        }

        // ===================== KHUNG THÔNG TIN MÔN HỌC =====================
        private DataRow DongDangChon => (bdsMonHoc.Current as DataRowView)?.Row;

        private void HienThiChiTiet()
        {
            cheDoThem = false;
            DataRow r = DongDangChon;
            txtMaMon.Text = r != null ? Chuoi(r["MAMH"]) : "";
            txtTenMon.Text = r != null ? Chuoi(r["TENMH"]) : "";
            txtMaMon.ReadOnly = true;
            txtTenMon.ReadOnly = !(coQuyenSua && r != null);
            btnLuu.Text = "Cập nhật";
            btnLuu.Enabled = coQuyenSua && r != null;
            btnXoa.Enabled = coQuyenSua && r != null;
        }

        // Thêm: xóa trắng khung để nhập môn mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDoThem = true;
            dgvMonHoc.ClearSelection();
            btnXoa.Enabled = false;
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtMaMon.ReadOnly = false;
            txtTenMon.ReadOnly = false;
            btnLuu.Text = "Thêm mới";
            btnLuu.Enabled = true;
            txtMaMon.Focus();
        }

        // Enter ở Mã môn -> sang Tên môn; Enter ở Tên môn -> bấm "Thêm mới" / "Cập nhật"
        private void txtChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (sender == txtMaMon) txtTenMon.Focus();
            else if (btnLuu.Enabled) btnLuu.PerformClick();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            if (cheDoThem) ThemMoi();
            else CapNhat();
        }

        private void ThemMoi()
        {
            string ma = txtMaMon.Text.Trim().ToUpper(), ten = txtTenMon.Text.Trim();
            if (!KiemTra(ma, ten, true)) return;
            if (!ChayLenh("INSERT INTO dbo.MONHOC (MAMH, TENMH) VALUES (@MAMH, @TENMH)", ma, ten, "Thêm môn học"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Them, MaMon = ma });
            txtTim.Clear();
            NapDuLieu(ma);
            MessageBox.Show("Đã thêm môn " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CapNhat()
        {
            DataRow r = DongDangChon;
            if (r == null) return;
            string ma = Chuoi(r["MAMH"]), tenCu = Chuoi(r["TENMH"]), ten = txtTenMon.Text.Trim();
            if (ten == tenCu)
            {
                MessageBox.Show("Tên môn học không thay đổi.", "Thông báo");
                return;
            }
            if (!KiemTra(ma, ten, false)) return;
            if (!ChayLenh("UPDATE dbo.MONHOC SET TENMH = @TENMH WHERE MAMH = @MAMH", ma, ten, "Cập nhật môn học"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Sua, MaMon = ma, TenMon = tenCu });
            NapDuLieu(ma);
            MessageBox.Show("Đã cập nhật môn " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        // Phím Delete trên bảng = bấm nút "Xóa môn"
        private void dgvMonHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || !btnXoa.Enabled) return;
            e.Handled = true;
            btnXoa_Click(btnXoa, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon;
            if (r == null || cheDoThem) { MessageBox.Show("Hãy chọn môn học cần xóa trong danh sách.", "Thông báo"); return; }
            string ma = Chuoi(r["MAMH"]), ten = Chuoi(r["TENMH"]);
            if (!KiemTraXoaDuoc(ma)) return;
            if (MessageBox.Show("Xóa môn " + ma + " - " + ten + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!ChayLenh("DELETE FROM dbo.MONHOC WHERE MAMH = @MAMH", ma, null, "Xóa môn học")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Xoa, MaMon = ma, TenMon = ten });
            NapDuLieu(null);
        }

        // Môn đã có bộ đề / đăng ký thi / bảng điểm thì không xóa được.
        // BODE, GIAOVIEN_DANGKY, BANGDIEM bị phân mảnh theo cơ sở -> kiểm tra ở cơ sở này
        // VÀ trên SERVER0 (có dữ liệu mọi cơ sở) qua sp_KiemTraMaTonTai 'MAMH_DUNG'.
        private bool KiemTraXoaDuoc(string ma)
        {
            try
            {
                string[,] bang = { { "BODE", "bộ đề" }, { "GIAOVIEN_DANGKY", "đăng ký thi" }, { "BANGDIEM", "bảng điểm" } };
                for (int i = 0; i < bang.GetLength(0); i++)
                    if (DemTrongCSDL("SELECT COUNT(*) FROM dbo." + bang[i, 0] + " WHERE MAMH = @ma", ma) > 0)
                    {
                        MessageBox.Show("Môn " + ma + " đã có " + bang[i, 1] + ", không xóa được.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (DaTonTai(c0, "MAMH_DUNG", ma))
                    {
                        MessageBox.Show("Môn " + ma + " đã có bộ đề / đăng ký thi / bảng điểm ở cơ sở khác, không xóa được.",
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
                case Loai.Them: return "thêm môn " + t.MaMon;
                case Loai.Xoa: return "xóa môn " + t.MaMon;
                default: return "sửa tên môn " + t.MaMon;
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
            string chon = t.MaMon;
            switch (t.Loai)
            {
                case Loai.Them: // đã thêm -> xóa lại
                    ok = KiemTraXoaDuoc(t.MaMon)
                         && ChayLenh("DELETE FROM dbo.MONHOC WHERE MAMH = @MAMH", t.MaMon, null, "Phục hồi");
                    chon = null;
                    break;
                case Loai.Xoa: // đã xóa -> thêm lại đúng dòng cũ
                    ok = KiemTraTrungHeThong(t.MaMon, t.TenMon, true)
                         && ChayLenh("INSERT INTO dbo.MONHOC (MAMH, TENMH) VALUES (@MAMH, @TENMH)", t.MaMon, t.TenMon, "Phục hồi");
                    break;
                case Loai.Sua: // đã sửa tên -> trả lại tên cũ
                    ok = KiemTraTrungHeThong(t.MaMon, t.TenMon, false)
                         && ChayLenh("UPDATE dbo.MONHOC SET TENMH = @TENMH WHERE MAMH = @MAMH", t.MaMon, t.TenMon, "Phục hồi");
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
                if (ma.Length == 0) loi.Add("Chưa nhập mã môn.");
                else if (ma.Length > 5 || ma.Contains(" ")) loi.Add("Mã môn tối đa 5 ký tự, không có khoảng trắng.");
            }
            if (ten.Length == 0) loi.Add("Chưa nhập tên môn.");
            else if (ten.Length > 40) loi.Add("Tên môn tối đa 40 ký tự.");

            // Trùng trong danh sách (MONHOC ở mỗi cơ sở có đủ mọi môn)
            foreach (DataRow r in dtMonHoc.Rows)
            {
                if (laThem && string.Equals(Chuoi(r["MAMH"]), ma, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Mã môn '" + ma + "' đã có trong danh sách.");
                if (!string.Equals(Chuoi(r["MAMH"]), ma, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(Chuoi(r["TENMH"]), ten, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Tên môn '" + ten + "' đã có trong danh sách.");
            }
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Distinct()), "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (laThem && (ma.Length == 0 || loi[0].StartsWith("Mã")) ? txtMaMon : txtTenMon).Focus();
                return false;
            }
            return KiemTraTrungHeThong(ma, ten, laThem);
        }

        // Môn vừa thêm / sửa ở cơ sở khác có thể chưa merge về đây: kiểm tra thêm trên SERVER0
        private bool KiemTraTrungHeThong(string ma, string ten, bool kiemTraMa)
        {
            List<string> loi = new List<string>();
            try
            {
                using (SqlConnection c0 = new SqlConnection(Program.connstr_publisher))
                {
                    c0.Open();
                    if (kiemTraMa && DaTonTai(c0, "MAMH", ma))
                        loi.Add("Mã môn '" + ma + "' đã tồn tại (có thể vừa được thêm ở cơ sở khác).");
                    if (DaTonTai(c0, "TENMH", ten, null, null, ma))
                        loi.Add("Tên môn '" + ten + "' đã tồn tại (có thể vừa được thêm ở cơ sở khác).");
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

        // Chạy 1 lệnh INSERT / UPDATE / DELETE trên MONHOC (tham số @MAMH, @TENMH)
        private bool ChayLenh(string sql, string ma, string ten, string tenThaoTac)
        {
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, Program.conn))
                {
                    cmd.Parameters.Add("@MAMH", SqlDbType.Char, 5).Value = ma;
                    if (sql.Contains("@TENMH")) cmd.Parameters.Add("@TENMH", SqlDbType.VarChar, 40).Value = ten;
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show(tenThaoTac + " không thành công: môn " + ma + " không còn trong CSDL.\nHãy bấm Làm mới.",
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
            NapDuLieu(null);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapDuLieu(DongDangChon != null ? Chuoi(DongDangChon["MAMH"]) : null);
        }
    }
}
