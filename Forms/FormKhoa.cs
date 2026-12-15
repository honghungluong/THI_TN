using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using static THITN.Forms.TroGiupNhapLieu;

namespace THITN.Forms
{
    // NHẬP KHOA: danh sách khoa + tìm theo tên khoa.
    //   COSO / GIANGVIEN: khoa của cơ sở đang đăng nhập.
    //   TRUONG          : khoa của TẤT CẢ cơ sở (đọc trực tiếp từ từng server phân mảnh trong v_GetCoSo,
    //                     bằng login TRUONG), thêm khoa thì chọn cơ sở trong combobox.
    // Nhập qua khung "Thông tin khoa"; mỗi thao tác ghi NGAY vào CSDL (không còn nút Ghi):
    //   Thêm      : xóa trắng khung để nhập khoa mới -> bấm "Thêm mới" để lưu
    //   Chọn dòng : nút đổi thành "Cập nhật" -> sửa tên khoa và lưu
    //   Xóa       : xóa ngay khoa đang chọn
    //   Phục hồi  : hoàn tác thao tác gần nhất đã làm trong form (chạy lệnh ngược lại)
    // Nhóm COSO và TRUONG được sửa; GIANGVIEN chỉ xem.
    public partial class FormKhoa : Form
    {
        private DataTable dtKhoa;
        private DataTable dtCoSo;   // MACS, TENCS, SERVER của các cơ sở được hiển thị
        private bool laTruong;
        private bool coQuyenSua;
        private string maCoSo = "", tenCoSo = "";
        private bool cheDoThem;   // true: khung đang nhập khoa mới

        // ===== Ngăn xếp Phục hồi: các thao tác đã ghi vào CSDL =====
        private enum Loai { Them, Xoa, Sua }

        private class ThaoTac
        {
            public Loai Loai;
            public string MaKhoa;
            public string TenKhoa;   // Xóa: tên lúc xóa; Sửa: tên cũ
            public string MaCoSo;    // Xóa: cơ sở lúc xóa
            public string Server;    // server phân mảnh chứa khoa
        }

        private readonly Stack<ThaoTac> nganXep = new Stack<ThaoTac>();

        public FormKhoa()
        {
            InitializeComponent();
        }

        private void FormKhoa_Load(object sender, EventArgs e)
        {
            // COSO và TRUONG được thêm / sửa / xóa khoa (TRUONG: trên cơ sở đang chọn ở FormMain); GIANGVIEN chỉ xem
            laTruong = Program.mGroup == "TRUONG";
            coQuyenSua = Program.mGroup == "COSO" || laTruong;
            dgvKhoa.ReadOnly = true; // nhập liệu qua khung Thông tin khoa
            btnThem.Enabled = coQuyenSua;

            bdsKhoa.CurrentChanged += (s, a) => HienThiChiTiet();
            NapDuLieu(null);
        }

        // ===================== NẠP DỮ LIỆU =====================
        private void NapDuLieu(string chonMaKhoa)
        {
            dtCoSo = new DataTable("COSO");
            dtCoSo.Columns.Add("MACS"); dtCoSo.Columns.Add("TENCS"); dtCoSo.Columns.Add("SERVER");
            dtKhoa = new DataTable("KHOA");
            foreach (string c in new[] { "MAKH", "TENKH", "MACS", "TENCS", "SERVER" }) dtKhoa.Columns.Add(c);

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
                            "SELECT RTRIM(MAKH), TENKH, RTRIM(MACS) FROM dbo.KHOA ORDER BY MAKH", cn))
                        using (SqlDataReader rd = cmd.ExecuteReader())
                            while (rd.Read())
                                dtKhoa.Rows.Add(rd.GetString(0), rd.GetString(1), rd.GetString(2), tencs, server);
                    }
                }
                catch (SqlException ex)
                {
                    loi.Add(server + ": " + ex.Message);
                }
            }
            dtKhoa.AcceptChanges();
            if (dtCoSo.Rows.Count > 0)
            {
                maCoSo = Chuoi(dtCoSo.Rows[0]["MACS"]);
                tenCoSo = Chuoi(dtCoSo.Rows[0]["TENCS"]);
            }
            lblCoSo.Text = laTruong ? "Tất cả cơ sở (" + dtCoSo.Rows.Count + ")" : "Cơ sở: " + maCoSo + " - " + tenCoSo;
            DatTieuDe();

            cmbCoSo.DisplayMember = "TENCS";
            cmbCoSo.ValueMember = "MACS";
            cmbCoSo.DataSource = dtCoSo;

            ThemCotTimKiem(dtKhoa, "TENKH", "TIM");
            colMACS.DataPropertyName = "TENCS"; // cột Cơ sở hiện tên cơ sở
            bdsKhoa.DataSource = dtKhoa;
            // Gắn lưới ở code (không gắn trong Designer: VS sẽ tự xóa các cột đã thiết kế)
            dgvKhoa.DataSource = bdsKhoa;
            bdsKhoa.Sort = "MACS, MAKH";
            Loc_Changed(null, EventArgs.Empty);
            if (chonMaKhoa != null)
            {
                int i = bdsKhoa.Find("MAKH", chonMaKhoa);
                if (i >= 0) bdsKhoa.Position = i;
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

        // Tiêu đề theo nhóm quyền:
        //   TRUONG (TR001, MAKH = NULL)  -> "QUẢN LÝ KHOA"
        //   COSO   (CS<n><xx>, MAKH = NULL) -> "QUẢN LÝ KHOA - CƠ SỞ n"
        //   GIANGVIEN                     -> "NHẬP KHOA (CHỈ XEM)"
        private void DatTieuDe()
        {
            switch (Program.mGroup)
            {
                case "TRUONG":
                    lblTieuDe.Text = "QUẢN LÝ KHOA";
                    break;
                case "COSO":
                    lblTieuDe.Text = tenCoSo.Length > 0 ? "QUẢN LÝ KHOA - " + tenCoSo.Trim().ToUpper() : "QUẢN LÝ KHOA";
                    break;
                default:
                    lblTieuDe.Text = "NHẬP KHOA (CHỈ XEM)";
                    break;
            }
        }

        private void CapNhatNut()
        {
            btnPhucHoi.Enabled = coQuyenSua && nganXep.Count > 0;
            btnPhucHoi.ToolTipText = nganXep.Count > 0 ? "Hoàn tác: " + MoTa(nganXep.Peek()) : "";
        }

        // Tìm kiếm: lọc ngay khi gõ, không phân biệt hoa thường / dấu
        private void Loc_Changed(object sender, EventArgs e)
        {
            bdsKhoa.Filter = LocTheoTen("TIM", txtTim.Text);
        }

        // ===================== KHUNG THÔNG TIN KHOA =====================
        private DataRow DongDangChon => (bdsKhoa.Current as DataRowView)?.Row;

        // Hiện khoa đang chọn; nút lưu thành "Cập nhật" (chỉ sửa được tên khoa)
        private void HienThiChiTiet()
        {
            cheDoThem = false;
            DataRow r = DongDangChon;
            txtMaKhoa.Text = r != null ? Chuoi(r["MAKH"]) : "";
            txtTenKhoa.Text = r != null ? Chuoi(r["TENKH"]) : "";
            if (r != null) cmbCoSo.SelectedValue = Chuoi(r["MACS"]);
            cmbCoSo.Enabled = false; // không hỗ trợ chuyển khoa sang cơ sở khác
            txtMaKhoa.ReadOnly = true;
            txtTenKhoa.ReadOnly = !(coQuyenSua && r != null);
            btnLuu.Text = "Cập nhật";
            btnLuu.Enabled = coQuyenSua && r != null;
            btnXoa.Enabled = coQuyenSua && r != null; // chỉ bật khi đang chọn 1 khoa trong bảng
        }

        // Thêm: xóa trắng khung để nhập khoa mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            cheDoThem = true;
            dgvKhoa.ClearSelection();
            btnXoa.Enabled = false; // đang nhập khoa mới, chưa có gì để xóa
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();
            // TRUONG chọn cơ sở cho khoa mới; COSO: cố định cơ sở của mình
            if (cmbCoSo.Items.Count > 0 && cmbCoSo.SelectedIndex < 0) cmbCoSo.SelectedIndex = 0;
            cmbCoSo.Enabled = laTruong && cmbCoSo.Items.Count > 1;
            txtMaKhoa.ReadOnly = false;
            txtTenKhoa.ReadOnly = false;
            btnLuu.Text = "Thêm mới";
            btnLuu.Enabled = true;
            txtMaKhoa.Focus();
        }

        // Enter ở Mã khoa -> sang Tên khoa; Enter ở Tên khoa -> bấm "Thêm mới" / "Cập nhật"
        private void txtChiTiet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (sender == txtMaKhoa) txtTenKhoa.Focus();
            else if (btnLuu.Enabled) btnLuu.PerformClick();
        }

        private void txtChiTiet_Validated(object sender, EventArgs e)
        {
            // Không còn ghi tạm vào lưới: dữ liệu chỉ được lưu khi bấm "Thêm mới" / "Cập nhật"
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!coQuyenSua) return;
            if (cheDoThem) ThemMoi();
            else CapNhat();
        }

        private void ThemMoi()
        {
            string ma = txtMaKhoa.Text.Trim().ToUpper(), ten = txtTenKhoa.Text.Trim();
            string macs = cmbCoSo.SelectedValue as string ?? maCoSo;
            if (macs.Length == 0) { MessageBox.Show("Hãy chọn cơ sở cho khoa.", "Thông báo"); return; }
            string server = ServerCuaCoSo(macs);
            if (!KiemTra(ma, ten, true)) return;
            if (!ChayLenh(server, "INSERT INTO dbo.KHOA (MAKH, TENKH, MACS) VALUES (@MAKH, @TENKH, @MACS)",
                    ma, ten, macs, "Thêm khoa"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Them, MaKhoa = ma, Server = server });
            txtTim.Clear();
            NapDuLieu(ma);
            MessageBox.Show("Đã thêm khoa " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CapNhat()
        {
            DataRow r = DongDangChon;
            if (r == null) return;
            string ma = Chuoi(r["MAKH"]), tenCu = Chuoi(r["TENKH"]), ten = txtTenKhoa.Text.Trim();
            if (ten == tenCu)
            {
                MessageBox.Show("Tên khoa không thay đổi.", "Thông báo");
                return;
            }
            if (!KiemTra(ma, ten, false)) return;
            string server = Chuoi(r["SERVER"]);
            if (!ChayLenh(server, "UPDATE dbo.KHOA SET TENKH = @TENKH WHERE MAKH = @MAKH", ma, ten, null, "Cập nhật khoa"))
                return;
            nganXep.Push(new ThaoTac { Loai = Loai.Sua, MaKhoa = ma, TenKhoa = tenCu, Server = server });
            NapDuLieu(ma);
            MessageBox.Show("Đã cập nhật khoa " + ma + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== XÓA =====================
        // Phím Delete trên bảng = bấm nút "Xóa khoa"
        private void dgvKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || !btnXoa.Enabled) return;
            e.Handled = true;
            btnXoa_Click(btnXoa, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongDangChon;
            if (r == null || cheDoThem) { MessageBox.Show("Hãy chọn khoa cần xóa trong danh sách.", "Thông báo"); return; }
            string ma = Chuoi(r["MAKH"]), ten = Chuoi(r["TENKH"]), macs = Chuoi(r["MACS"]), server = Chuoi(r["SERVER"]);
            if (!KiemTraXoaDuoc(server, ma)) return;
            if (MessageBox.Show("Xóa khoa " + ma + " - " + ten + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            if (!ChayLenh(server, "DELETE FROM dbo.KHOA WHERE MAKH = @MAKH", ma, null, null, "Xóa khoa")) return;
            nganXep.Push(new ThaoTac { Loai = Loai.Xoa, MaKhoa = ma, TenKhoa = ten, MaCoSo = macs, Server = server });
            NapDuLieu(null);
        }

        // Khoa còn lớp hoặc giảng viên thì không xóa được
        private bool KiemTraXoaDuoc(string server, string ma)
        {
            try
            {
                if (Dem(server, "SELECT COUNT(*) FROM dbo.LOP WHERE MAKH = @ma", ma) > 0)
                {
                    MessageBox.Show("Khoa " + ma + " vẫn còn lớp, không xóa được.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (Dem(server, "SELECT COUNT(*) FROM dbo.GIAOVIEN WHERE MAKH = @ma", ma) > 0)
                {
                    MessageBox.Show("Khoa " + ma + " vẫn còn giảng viên, không xóa được.", "Thông báo",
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
                case Loai.Them: return "thêm khoa " + t.MaKhoa;
                case Loai.Xoa: return "xóa khoa " + t.MaKhoa;
                default: return "sửa tên khoa " + t.MaKhoa;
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
            string chon = t.MaKhoa;
            switch (t.Loai)
            {
                case Loai.Them: // đã thêm -> xóa lại
                    ok = KiemTraXoaDuoc(t.Server, t.MaKhoa)
                         && ChayLenh(t.Server, "DELETE FROM dbo.KHOA WHERE MAKH = @MAKH", t.MaKhoa, null, null, "Phục hồi");
                    chon = null;
                    break;
                case Loai.Xoa: // đã xóa -> thêm lại đúng dòng cũ
                    ok = KiemTraTrungHeThong(t.MaKhoa, t.TenKhoa, true)
                         && ChayLenh(t.Server, "INSERT INTO dbo.KHOA (MAKH, TENKH, MACS) VALUES (@MAKH, @TENKH, @MACS)",
                                     t.MaKhoa, t.TenKhoa, t.MaCoSo, "Phục hồi");
                    break;
                case Loai.Sua: // đã sửa tên -> trả lại tên cũ
                    ok = KiemTraTrungHeThong(t.MaKhoa, t.TenKhoa, false)
                         && ChayLenh(t.Server, "UPDATE dbo.KHOA SET TENKH = @TENKH WHERE MAKH = @MAKH",
                                     t.MaKhoa, t.TenKhoa, null, "Phục hồi");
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
                if (ma.Length == 0) loi.Add("Chưa nhập mã khoa.");
                else if (ma.Length > 8 || ma.Contains(" ")) loi.Add("Mã khoa tối đa 8 ký tự, không có khoảng trắng.");
            }
            if (ten.Length == 0) loi.Add("Chưa nhập tên khoa.");
            else if (ten.Length > 50) loi.Add("Tên khoa tối đa 50 ký tự.");

            // Trùng trong danh sách của cơ sở này
            foreach (DataRow r in dtKhoa.Rows)
            {
                if (laThem && string.Equals(Chuoi(r["MAKH"]), ma, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Mã khoa '" + ma + "' đã có trong danh sách.");
                if (!string.Equals(Chuoi(r["MAKH"]), ma, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(Chuoi(r["TENKH"]), ten, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Tên khoa '" + ten + "' đã có trong danh sách.");
            }
            if (loi.Count > 0)
            {
                MessageBox.Show(string.Join("\n", loi.Distinct()), "Dữ liệu chưa hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (laThem && (ma.Length == 0 || loi[0].StartsWith("Mã")) ? txtMaKhoa : txtTenKhoa).Focus();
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
                    if (kiemTraMa && DaTonTai(c0, "MAKH", ma))
                        loi.Add("Mã khoa '" + ma + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
                    if (DaTonTai(c0, "TENKH", ten, null, ma))
                        loi.Add("Tên khoa '" + ten + "' đã tồn tại (ở cơ sở này hoặc cơ sở khác).");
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
                cmd.Parameters.AddWithValue("@ma", ma);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Chạy 1 lệnh INSERT / UPDATE / DELETE trên KHOA ở server phân mảnh chứa khoa (tham số @MAKH, @TENKH, @MACS)
        private bool ChayLenh(string server, string sql, string ma, string ten, string macs, string tenThaoTac)
        {
            try
            {
                using (SqlConnection cn = MoKetNoi(server))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@MAKH", SqlDbType.NChar, 8).Value = ma;
                    if (sql.Contains("@TENKH")) cmd.Parameters.Add("@TENKH", SqlDbType.NVarChar, 50).Value = ten;
                    if (sql.Contains("@MACS")) cmd.Parameters.Add("@MACS", SqlDbType.NChar, 3).Value = macs;
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show(tenThaoTac + " không thành công: khoa " + ma + " không còn trong CSDL.\nHãy bấm Làm mới.",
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

        // ===================== LÀM MỚI / THOÁT =====================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            NapDuLieu(DongDangChon != null ? Chuoi(DongDangChon["MAKH"]) : null);
        }

    }
}
