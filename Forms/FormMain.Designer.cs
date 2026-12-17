namespace THITN.Forms
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaoLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhoa = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSinhVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGiangVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMonHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.sepMonHoc = new System.Windows.Forms.ToolStripSeparator();
            this.mnuBoDe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhapCauHoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangKyThi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThiThu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBcDSDK = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBcBangDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBcKetQua = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripCoSo = new System.Windows.Forms.ToolStrip();
            this.lblChonCoSo = new System.Windows.Forms.ToolStripLabel();
            this.cmbCoSo = new System.Windows.Forms.ToolStripComboBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip.SuspendLayout();
            this.toolStripCoSo.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuBoDe,
            this.mnuThi,
            this.mnuBaoCao});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.menuStrip.Size = new System.Drawing.Size(667, 25);
            this.menuStrip.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTaoLogin,
            this.mnuDangXuat,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(79, 23);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuTaoLogin
            // 
            this.mnuTaoLogin.Name = "mnuTaoLogin";
            this.mnuTaoLogin.Size = new System.Drawing.Size(141, 24);
            this.mnuTaoLogin.Text = "Tạo login";
            this.mnuTaoLogin.Click += new System.EventHandler(this.mnuTaoLogin_Click);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(141, 24);
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(141, 24);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKhoa,
            this.mnuLop,
            this.mnuMonHoc,
            this.sepMonHoc,
            this.mnuSinhVien,
            this.mnuGiangVien});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(84, 23);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuKhoa
            // 
            this.mnuKhoa.Name = "mnuKhoa";
            this.mnuKhoa.Size = new System.Drawing.Size(180, 24);
            this.mnuKhoa.Text = "Khoa";
            this.mnuKhoa.Click += new System.EventHandler(this.mnuKhoa_Click);
            // 
            // mnuLop
            // 
            this.mnuLop.Name = "mnuLop";
            this.mnuLop.Size = new System.Drawing.Size(180, 24);
            this.mnuLop.Text = "Lớp";
            this.mnuLop.Click += new System.EventHandler(this.mnuLop_Click);
            // 
            // mnuSinhVien
            // 
            this.mnuSinhVien.Name = "mnuSinhVien";
            this.mnuSinhVien.Size = new System.Drawing.Size(180, 24);
            this.mnuSinhVien.Text = "Nhập sinh viên";
            this.mnuSinhVien.Click += new System.EventHandler(this.mnuSinhVien_Click);
            // 
            // mnuGiangVien
            // 
            this.mnuGiangVien.Name = "mnuGiangVien";
            this.mnuGiangVien.Size = new System.Drawing.Size(180, 24);
            this.mnuGiangVien.Text = "Giảng viên";
            this.mnuGiangVien.Click += new System.EventHandler(this.mnuGiangVien_Click);
            // 
            // mnuMonHoc
            // 
            this.mnuMonHoc.Name = "mnuMonHoc";
            this.mnuMonHoc.Size = new System.Drawing.Size(180, 24);
            this.mnuMonHoc.Text = "Môn học";
            this.mnuMonHoc.Click += new System.EventHandler(this.mnuMonHoc_Click);
            // 
            // sepMonHoc
            // 
            this.sepMonHoc.Name = "sepMonHoc";
            this.sepMonHoc.Size = new System.Drawing.Size(177, 6);
            // 
            // mnuBoDe
            // 
            this.mnuBoDe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhapCauHoi});
            this.mnuBoDe.Name = "mnuBoDe";
            this.mnuBoDe.Size = new System.Drawing.Size(56, 23);
            this.mnuBoDe.Text = "Bộ đề";
            // 
            // mnuNhapCauHoi
            // 
            this.mnuNhapCauHoi.Name = "mnuNhapCauHoi";
            this.mnuNhapCauHoi.Size = new System.Drawing.Size(185, 24);
            this.mnuNhapCauHoi.Text = "Nhập/sửa câu hỏi";
            this.mnuNhapCauHoi.Click += new System.EventHandler(this.mnuNhapCauHoi_Click);
            // 
            // mnuThi
            // 
            this.mnuThi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangKyThi,
            this.mnuThiThu});
            this.mnuThi.Name = "mnuThi";
            this.mnuThi.Size = new System.Drawing.Size(39, 23);
            this.mnuThi.Text = "Thi";
            // 
            // mnuDangKyThi
            // 
            this.mnuDangKyThi.Name = "mnuDangKyThi";
            this.mnuDangKyThi.Size = new System.Drawing.Size(149, 24);
            this.mnuDangKyThi.Text = "Đăng ký thi";
            this.mnuDangKyThi.Click += new System.EventHandler(this.mnuDangKyThi_Click);
            // 
            // mnuThiThu
            // 
            this.mnuThiThu.Name = "mnuThiThu";
            this.mnuThiThu.Size = new System.Drawing.Size(149, 24);
            this.mnuThiThu.Text = "Thi thử";
            this.mnuThiThu.Click += new System.EventHandler(this.mnuThiThu_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBcDSDK,
            this.mnuBcBangDiem,
            this.mnuBcKetQua});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(69, 23);
            this.mnuBaoCao.Text = "Báo cáo";
            // 
            // mnuBcDSDK
            // 
            this.mnuBcDSDK.Name = "mnuBcDSDK";
            this.mnuBcDSDK.Size = new System.Drawing.Size(228, 24);
            this.mnuBcDSDK.Text = "Danh sách đăng ký thi";
            this.mnuBcDSDK.Click += new System.EventHandler(this.mnuBcDSDK_Click);
            // 
            // mnuBcBangDiem
            // 
            this.mnuBcBangDiem.Name = "mnuBcBangDiem";
            this.mnuBcBangDiem.Size = new System.Drawing.Size(228, 24);
            this.mnuBcBangDiem.Text = "Bảng điểm môn học";
            this.mnuBcBangDiem.Click += new System.EventHandler(this.mnuBcBangDiem_Click);
            // 
            // mnuBcKetQua
            // 
            this.mnuBcKetQua.Name = "mnuBcKetQua";
            this.mnuBcKetQua.Size = new System.Drawing.Size(228, 24);
            this.mnuBcKetQua.Text = "Kết quả thi của sinh viên";
            this.mnuBcKetQua.Click += new System.EventHandler(this.mnuBcKetQua_Click);
            // 
            // toolStripCoSo
            // 
            this.toolStripCoSo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStripCoSo.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblChonCoSo,
            this.cmbCoSo});
            this.toolStripCoSo.Location = new System.Drawing.Point(0, 18);
            this.toolStripCoSo.Name = "toolStripCoSo";
            this.toolStripCoSo.Size = new System.Drawing.Size(667, 18);
            this.toolStripCoSo.TabIndex = 1;
            this.toolStripCoSo.Visible = false;
            // 
            // lblChonCoSo
            // 
            this.lblChonCoSo.Name = "lblChonCoSo";
            this.lblChonCoSo.Size = new System.Drawing.Size(47, 15);
            this.lblChonCoSo.Text = "Cơ sở:";
            // 
            // cmbCoSo
            // 
            this.cmbCoSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoSo.Name = "cmbCoSo";
            this.cmbCoSo.Size = new System.Drawing.Size(135, 18);
            this.cmbCoSo.SelectedIndexChanged += new System.EventHandler(this.cmbCoSo_SelectedIndexChanged);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 400);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 9, 0);
            this.statusStrip.Size = new System.Drawing.Size(667, 22);
            this.statusStrip.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(182, 17);
            this.lblStatus.Text = "MAGV: | Họ tên: | Nhóm: | Server:";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 422);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStripCoSo);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thi trắc nghiệm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStripCoSo.ResumeLayout(false);
            this.toolStripCoSo.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuTaoLogin;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuKhoa;
        private System.Windows.Forms.ToolStripMenuItem mnuLop;
        private System.Windows.Forms.ToolStripMenuItem mnuSinhVien;
        private System.Windows.Forms.ToolStripMenuItem mnuGiangVien;
        private System.Windows.Forms.ToolStripMenuItem mnuMonHoc;
        private System.Windows.Forms.ToolStripSeparator sepMonHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuBoDe;
        private System.Windows.Forms.ToolStripMenuItem mnuNhapCauHoi;
        private System.Windows.Forms.ToolStripMenuItem mnuThi;
        private System.Windows.Forms.ToolStripMenuItem mnuDangKyThi;
        private System.Windows.Forms.ToolStripMenuItem mnuThiThu;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuBcDSDK;
        private System.Windows.Forms.ToolStripMenuItem mnuBcBangDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuBcKetQua;
        private System.Windows.Forms.ToolStrip toolStripCoSo;
        private System.Windows.Forms.ToolStripLabel lblChonCoSo;
        private System.Windows.Forms.ToolStripComboBox cmbCoSo;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
