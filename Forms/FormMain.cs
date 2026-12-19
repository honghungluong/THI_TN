using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace THITN.Forms
{
    public partial class FormMain : Form
    {
        // true khi người dùng chọn Hệ thống -> Đăng xuất: FormDangNhap sẽ hiện lại
        // thay vì thoát ứng dụng
        public bool DangXuat { get; private set; }

        private bool dangNapCoSo = false; // tránh xử lý SelectedIndexChanged khi đang nạp combobox

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            PhanQuyenMenu();
            MdiChildActivate += (s, ev) => CapNhatThanhCoSo();
            NapCoSoChoTruong();
            CapNhatStatus();
        }

        // Ẩn/hiện menu theo nhóm quyền (Program.mGroup: TRUONG / COSO / GIANGVIEN)
        private void PhanQuyenMenu()
        {
            string nhom = Program.mGroup;
            bool laTruong = nhom == "TRUONG";
            bool laCoSo = nhom == "COSO";
            bool laGiangVien = nhom == "GIANGVIEN";

            // Hệ thống
            mnuTaoLogin.Visible = laTruong || laCoSo;

            // Danh mục: chỉ TRUONG và COSO (quyền sửa từng danh mục kiểm tra trong từng form); GIANGVIEN không thấy
            mnuDanhMuc.Visible = laTruong || laCoSo;

            // Bộ đề, Thi: chỉ GIANGVIEN và COSO; TRUONG không được
            mnuBoDe.Visible = laGiangVien || laCoSo;
            mnuThi.Visible = laGiangVien || laCoSo;

            // Báo cáo: mọi nhóm

            // Chọn cơ sở: chỉ TRUONG
            toolStripCoSo.Visible = laTruong;
        }

        // TRUONG được chọn cơ sở để xem dữ liệu. Danh sách cơ sở lấy từ v_GetCoSo
        // (đã nạp lúc đăng nhập vào Program.bds_dspm: cột TENHIENTHI, TENSERVER)
        private void NapCoSoChoTruong()
        {
            if (Program.mGroup != "TRUONG") return;
            DataTable dt = Program.bds_dspm.DataSource as DataTable;
            if (dt == null) return;

            dangNapCoSo = true;
            cmbCoSo.ComboBox.DisplayMember = "TENHIENTHI";
            cmbCoSo.ComboBox.ValueMember = "TENSERVER";
            cmbCoSo.ComboBox.DataSource = dt.Copy();
            cmbCoSo.ComboBox.SelectedValue = Program.servername;
            dangNapCoSo = false;
        }

        private void cmbCoSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapCoSo) return;
            string serverMoi = cmbCoSo.ComboBox.SelectedValue as string;
            if (string.IsNullOrEmpty(serverMoi) || serverMoi == Program.servername) return;

            // Đóng các form con đang dùng dữ liệu của cơ sở cũ; FormLop / FormMonHoc / FormSinhVien / FormGiangVien (TRUONG xem theo cơ sở)
            // giữ lại và nạp lại; FormKhoa không phụ thuộc cơ sở đang chọn nên cũng giữ lại
            foreach (Form f in MdiChildren)
                if (!(f is FormLop || f is FormKhoa || f is FormSinhVien || f is FormMonHoc || f is FormGiangVien)) f.Close();

            // Kết nối lại bằng chính login/password của giảng viên (TRUONG có login trên cả 2 cơ sở)
            string serverCu = Program.servername;
            Program.servername = serverMoi;
            if (Program.KetNoi() == 0)
            {
                // Không kết nối được -> quay về cơ sở cũ
                Program.servername = serverCu;
                Program.KetNoi();
                dangNapCoSo = true;
                cmbCoSo.ComboBox.SelectedValue = serverCu;
                dangNapCoSo = false;
            }
            Program.mChinhanh = cmbCoSo.SelectedIndex;
            CapNhatStatus();
            foreach (Form f in MdiChildren)
                if (f is FormLop fLop) fLop.NapLai();
                else if (f is FormMonHoc fMon) fMon.NapLai();
                else if (f is FormSinhVien fSV) fSV.NapLai();
                else if (f is FormGiangVien fGV) fGV.NapLai();
        }

        // Thanh chọn cơ sở (chỉ TRUONG): ẩn khi form con đang mở là FormKhoa (FormKhoa tự đọc mọi cơ sở),
        // hiện lại khi chuyển sang form con khác hoặc không còn form con nào
        private void CapNhatThanhCoSo()
        {
            bool hien = Program.mGroup == "TRUONG" && !(ActiveMdiChild is FormKhoa);
            if (toolStripCoSo.Visible == hien) return;
            SuspendLayout();
            toolStripCoSo.Visible = hien;
            ResumeLayout(true);
        }

        private void CapNhatStatus()
        {
            lblStatus.Text = "MAGV: " + Program.username
                + "   |   Họ tên: " + Program.mHoten
                + "   |   Nhóm: " + Program.mGroup
                + "   |   Server: " + Program.servername;
        }

        // Mở form con trong MDI; nếu form cùng loại đang mở thì đưa lên trước, không mở trùng
        private void MoForm<T>() where T : Form, new()
        {
            Form daMo = MdiChildren.FirstOrDefault(f => f is T);
            if (daMo != null)
            {
                daMo.Activate();
                return;
            }
            T f2 = new T();
            f2.MdiParent = this;
            f2.WindowState = FormWindowState.Maximized;
            f2.Show();
        }

        // ===== Hệ thống =====
        private void mnuTaoLogin_Click(object sender, EventArgs e) { MoForm<FormTaoLogin>(); }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DangXuat = true;
            Close();
        }

        // Thoát: đóng FormMain và quay lại form đăng nhập (giống Đăng xuất, không hỏi lại).
        // Nút X của cửa sổ vẫn thoát ứng dụng.
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        // Nếu việc đóng bị hủy (vd form con còn thay đổi chưa ghi và người dùng chọn không bỏ)
        // thì bỏ cờ DangXuat, để lần sau bấm X vẫn thoát ứng dụng như bình thường.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel) DangXuat = false;
        }

        // ===== Danh mục =====
        private void mnuKhoa_Click(object sender, EventArgs e) { MoForm<FormKhoa>(); }
        private void mnuLop_Click(object sender, EventArgs e) { MoForm<FormLop>(); }
        private void mnuSinhVien_Click(object sender, EventArgs e) { MoForm<FormSinhVien>(); }
        private void mnuGiangVien_Click(object sender, EventArgs e) { MoForm<FormGiangVien>(); }
        private void mnuMonHoc_Click(object sender, EventArgs e) { MoForm<FormMonHoc>(); }

        // ===== Bộ đề =====
        private void mnuNhapCauHoi_Click(object sender, EventArgs e) { MoForm<FormBoDe>(); }

        // ===== Thi =====
        private void mnuDangKyThi_Click(object sender, EventArgs e) { MoForm<FormDangKyThi>(); }
        private void mnuThiThu_Click(object sender, EventArgs e) { MoForm<FormThiThu>(); }

        // ===== Báo cáo =====
        private void mnuBcDSDK_Click(object sender, EventArgs e) { MoForm<FormBaoCaoDSDK>(); }
        private void mnuBcBangDiem_Click(object sender, EventArgs e) { MoForm<FormBaoCaoBangDiem>(); }
        private void mnuBcKetQua_Click(object sender, EventArgs e) { MoForm<FormBaoCaoKetQua>(); }
    }
}
