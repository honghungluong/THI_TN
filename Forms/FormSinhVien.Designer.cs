namespace THITN.Forms
{
    partial class FormSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.btnThem = new System.Windows.Forms.ToolStripButton();
            this.btnPhucHoi = new System.Windows.Forms.ToolStripButton();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnLamMoi = new System.Windows.Forms.ToolStripButton();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlLop = new System.Windows.Forms.Panel();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.colMALOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENLOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENCS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTimLop = new System.Windows.Forms.Panel();
            this.lblTimLop = new System.Windows.Forms.Label();
            this.txtTimLop = new System.Windows.Forms.TextBox();
            this.lblCoSo = new System.Windows.Forms.Label();
            this.splitter = new System.Windows.Forms.Splitter();
            this.pnlSinhVien = new System.Windows.Forms.Panel();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.colMASV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNGAYSINH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDIACHI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlNutLuoi = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.pnlTimSV = new System.Windows.Forms.Panel();
            this.lblTimSV = new System.Windows.Forms.Label();
            this.txtTimSV = new System.Windows.Forms.TextBox();
            this.lblLopDangChon = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaSV = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.lblHo = new System.Windows.Forms.Label();
            this.txtHo = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblLopSV = new System.Windows.Forms.Label();
            this.cmbLop = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.bdsLop = new System.Windows.Forms.BindingSource(this.components);
            this.bdsSinhVien = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            this.pnlLop.SuspendLayout();
            this.pnlTimLop.SuspendLayout();
            this.pnlSinhVien.SuspendLayout();
            this.pnlNutLuoi.SuspendLayout();
            this.pnlTimSV.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsSinhVien)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip
            // 
            this.toolStrip.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnThem,
            this.btnPhucHoi,
            this.sep1,
            this.btnLamMoi});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1100, 26);
            this.toolStrip.TabIndex = 0;
            // 
            // btnThem
            // 
            this.btnThem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnThem.Name = "btnThem";
            this.btnThem.Text = "Thêm";
            this.btnThem.ToolTipText = "Thêm sinh viên vào lớp đang chọn";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnPhucHoi
            // 
            this.btnPhucHoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPhucHoi.Name = "btnPhucHoi";
            this.btnPhucHoi.Text = "Phục hồi";
            this.btnPhucHoi.Click += new System.EventHandler(this.btnPhucHoi_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 26);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1100, 45);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "NHẬP SINH VIÊN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLop (danh sách lớp, bên trái)
            // 
            this.pnlLop.Controls.Add(this.dgvLop);
            this.pnlLop.Controls.Add(this.pnlTimLop);
            this.pnlLop.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pnlLop.Location = new System.Drawing.Point(0, 71);
            this.pnlLop.Name = "pnlLop";
            this.pnlLop.Size = new System.Drawing.Size(420, 409);
            this.pnlLop.TabIndex = 2;
            // 
            // pnlTimLop
            // 
            this.pnlTimLop.Controls.Add(this.lblTimLop);
            this.pnlTimLop.Controls.Add(this.txtTimLop);
            this.pnlTimLop.Controls.Add(this.lblCoSo);
            this.pnlTimLop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimLop.Location = new System.Drawing.Point(0, 0);
            this.pnlTimLop.Name = "pnlTimLop";
            this.pnlTimLop.Size = new System.Drawing.Size(420, 64);
            this.pnlTimLop.TabIndex = 0;
            // 
            // lblTimLop
            // 
            this.lblTimLop.AutoSize = true;
            this.lblTimLop.Location = new System.Drawing.Point(8, 8);
            this.lblTimLop.Name = "lblTimLop";
            this.lblTimLop.Text = "Tìm theo tên lớp:";
            // 
            // txtTimLop
            // 
            this.txtTimLop.Location = new System.Drawing.Point(130, 5);
            this.txtTimLop.Name = "txtTimLop";
            this.txtTimLop.Size = new System.Drawing.Size(280, 25);
            this.txtTimLop.TabIndex = 0;
            this.txtTimLop.TextChanged += new System.EventHandler(this.LocLop_Changed);
            // 
            // lblCoSo
            // 
            this.lblCoSo.Location = new System.Drawing.Point(8, 38);
            this.lblCoSo.Name = "lblCoSo";
            this.lblCoSo.Size = new System.Drawing.Size(400, 20);
            this.lblCoSo.Text = "Cơ sở: ...";
            // 
            // dgvLop
            // 
            this.dgvLop.AllowUserToAddRows = false;
            this.dgvLop.AllowUserToDeleteRows = false;
            this.dgvLop.AutoGenerateColumns = false;
            this.dgvLop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMALOP, this.colTENLOP, this.colTENCS});
            this.dgvLop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLop.Location = new System.Drawing.Point(0, 64);
            this.dgvLop.MultiSelect = false;
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.ReadOnly = true;
            this.dgvLop.RowHeadersWidth = 25;
            this.dgvLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLop.Size = new System.Drawing.Size(420, 345);
            this.dgvLop.TabIndex = 1;
            this.dgvLop.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMALOP
            // 
            this.colMALOP.DataPropertyName = "MALOP";
            this.colMALOP.HeaderText = "Mã lớp";
            this.colMALOP.Name = "colMALOP";
            this.colMALOP.FillWeight = 60F;
            // 
            // colTENLOP
            // 
            this.colTENLOP.DataPropertyName = "TENLOP";
            this.colTENLOP.HeaderText = "Tên lớp";
            this.colTENLOP.Name = "colTENLOP";
            this.colTENLOP.FillWeight = 150F;
            // 
            // colTENCS
            // 
            this.colTENCS.DataPropertyName = "TENCS";
            this.colTENCS.HeaderText = "Cơ sở";
            this.colTENCS.Name = "colTENCS";
            this.colTENCS.FillWeight = 60F;
            // 
            // splitter
            // 
            this.splitter.Location = new System.Drawing.Point(420, 71);
            this.splitter.Name = "splitter";
            this.splitter.Size = new System.Drawing.Size(5, 409);
            this.splitter.TabIndex = 3;
            this.splitter.TabStop = false;
            // 
            // pnlSinhVien (sinh viên của lớp đang chọn - subform)
            // 
            this.pnlSinhVien.Controls.Add(this.dgvSinhVien);
            this.pnlSinhVien.Controls.Add(this.pnlNutLuoi);
            this.pnlSinhVien.Controls.Add(this.pnlTimSV);
            this.pnlSinhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSinhVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pnlSinhVien.Location = new System.Drawing.Point(425, 71);
            this.pnlSinhVien.Name = "pnlSinhVien";
            this.pnlSinhVien.Size = new System.Drawing.Size(675, 409);
            this.pnlSinhVien.TabIndex = 4;
            // 
            // pnlTimSV
            // 
            this.pnlTimSV.Controls.Add(this.lblTimSV);
            this.pnlTimSV.Controls.Add(this.txtTimSV);
            this.pnlTimSV.Controls.Add(this.lblLopDangChon);
            this.pnlTimSV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimSV.Location = new System.Drawing.Point(0, 0);
            this.pnlTimSV.Name = "pnlTimSV";
            this.pnlTimSV.Size = new System.Drawing.Size(675, 64);
            this.pnlTimSV.TabIndex = 0;
            // 
            // lblTimSV
            // 
            this.lblTimSV.AutoSize = true;
            this.lblTimSV.Location = new System.Drawing.Point(8, 8);
            this.lblTimSV.Name = "lblTimSV";
            this.lblTimSV.Text = "Tìm theo họ tên:";
            // 
            // txtTimSV
            // 
            this.txtTimSV.Location = new System.Drawing.Point(125, 5);
            this.txtTimSV.Name = "txtTimSV";
            this.txtTimSV.Size = new System.Drawing.Size(250, 25);
            this.txtTimSV.TabIndex = 0;
            this.txtTimSV.TextChanged += new System.EventHandler(this.LocSV_Changed);
            // 
            // lblLopDangChon
            // 
            this.lblLopDangChon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLopDangChon.Location = new System.Drawing.Point(8, 38);
            this.lblLopDangChon.Name = "lblLopDangChon";
            this.lblLopDangChon.Size = new System.Drawing.Size(600, 20);
            this.lblLopDangChon.Text = "Sinh viên của lớp: ...";
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AutoGenerateColumns = false;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMASV, this.colHO, this.colTEN, this.colNGAYSINH, this.colDIACHI});
            this.dgvSinhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSinhVien.Location = new System.Drawing.Point(0, 64);
            this.dgvSinhVien.MultiSelect = false;
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.ReadOnly = true;
            this.dgvSinhVien.RowHeadersWidth = 25;
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSinhVien.Size = new System.Drawing.Size(555, 345);
            this.dgvSinhVien.TabIndex = 1;
            this.dgvSinhVien.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvSinhVien_KeyDown);
            this.dgvSinhVien.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMASV
            // 
            this.colMASV.DataPropertyName = "MASV";
            this.colMASV.HeaderText = "Mã SV";
            this.colMASV.Name = "colMASV";
            this.colMASV.FillWeight = 50F;
            // 
            // colHO
            // 
            this.colHO.DataPropertyName = "HO";
            this.colHO.HeaderText = "Họ";
            this.colHO.Name = "colHO";
            this.colHO.FillWeight = 90F;
            // 
            // colTEN
            // 
            this.colTEN.DataPropertyName = "TEN";
            this.colTEN.HeaderText = "Tên";
            this.colTEN.Name = "colTEN";
            this.colTEN.FillWeight = 45F;
            // 
            // colNGAYSINH
            // 
            this.colNGAYSINH.DataPropertyName = "NGAYSINH";
            this.colNGAYSINH.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colNGAYSINH.HeaderText = "Ngày sinh";
            this.colNGAYSINH.Name = "colNGAYSINH";
            this.colNGAYSINH.FillWeight = 55F;
            // 
            // colDIACHI
            // 
            this.colDIACHI.DataPropertyName = "DIACHI";
            this.colDIACHI.HeaderText = "Địa chỉ";
            this.colDIACHI.Name = "colDIACHI";
            this.colDIACHI.FillWeight = 150F;
            // 
            // pnlNutLuoi (nút thao tác ngay bên phải bảng sinh viên)
            // 
            this.pnlNutLuoi.Controls.Add(this.btnXoa);
            this.pnlNutLuoi.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNutLuoi.Location = new System.Drawing.Point(555, 64);
            this.pnlNutLuoi.Name = "pnlNutLuoi";
            this.pnlNutLuoi.Padding = new System.Windows.Forms.Padding(8);
            this.pnlNutLuoi.Size = new System.Drawing.Size(120, 345);
            this.pnlNutLuoi.TabIndex = 2;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(83)))), ((int)(((byte)(79)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(10, 10);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 34);
            this.btnXoa.TabIndex = 0;
            this.btnXoa.Text = "Xóa SV";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaSV);
            this.grpThongTin.Controls.Add(this.txtMaSV);
            this.grpThongTin.Controls.Add(this.lblHo);
            this.grpThongTin.Controls.Add(this.txtHo);
            this.grpThongTin.Controls.Add(this.lblTen);
            this.grpThongTin.Controls.Add(this.txtTen);
            this.grpThongTin.Controls.Add(this.lblNgaySinh);
            this.grpThongTin.Controls.Add(this.dtpNgaySinh);
            this.grpThongTin.Controls.Add(this.lblDiaChi);
            this.grpThongTin.Controls.Add(this.txtDiaChi);
            this.grpThongTin.Controls.Add(this.lblLopSV);
            this.grpThongTin.Controls.Add(this.cmbLop);
            this.grpThongTin.Controls.Add(this.btnLuu);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpThongTin.Location = new System.Drawing.Point(0, 480);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1100, 120);
            this.grpThongTin.TabIndex = 5;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin sinh viên";
            // 
            // lblMaSV
            // 
            this.lblMaSV.AutoSize = true;
            this.lblMaSV.Location = new System.Drawing.Point(20, 33);
            this.lblMaSV.Name = "lblMaSV";
            this.lblMaSV.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            this.txtMaSV.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaSV.Location = new System.Drawing.Point(95, 30);
            this.txtMaSV.MaxLength = 8;
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(120, 25);
            this.txtMaSV.TabIndex = 0;
            this.txtMaSV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblHo
            // 
            this.lblHo.AutoSize = true;
            this.lblHo.Location = new System.Drawing.Point(235, 33);
            this.lblHo.Name = "lblHo";
            this.lblHo.Text = "Họ:";
            // 
            // txtHo
            // 
            this.txtHo.Location = new System.Drawing.Point(275, 30);
            this.txtHo.MaxLength = 40;
            this.txtHo.Name = "txtHo";
            this.txtHo.Size = new System.Drawing.Size(250, 25);
            this.txtHo.TabIndex = 1;
            this.txtHo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(545, 33);
            this.lblTen.Name = "lblTen";
            this.lblTen.Text = "Tên:";
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(590, 30);
            this.txtTen.MaxLength = 10;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(120, 25);
            this.txtTen.TabIndex = 2;
            this.txtTen.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(730, 33);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh (bỏ chọn ô check = không có ngày sinh)
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(810, 30);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(150, 25);
            this.dtpNgaySinh.TabIndex = 3;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(20, 75);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(95, 72);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(430, 25);
            this.txtDiaChi.TabIndex = 4;
            this.txtDiaChi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblLopSV
            // 
            this.lblLopSV.AutoSize = true;
            this.lblLopSV.Location = new System.Drawing.Point(545, 75);
            this.lblLopSV.Name = "lblLopSV";
            this.lblLopSV.Text = "Lớp:";
            // 
            // cmbLop (chỉ các lớp cùng cơ sở)
            // 
            this.cmbLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLop.Enabled = false;
            this.cmbLop.Location = new System.Drawing.Point(590, 72);
            this.cmbLop.Name = "cmbLop";
            this.cmbLop.Size = new System.Drawing.Size(250, 25);
            this.cmbLop.TabIndex = 5;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(860, 68);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 32);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Thêm mới";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FormSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.pnlSinhVien);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.pnlLop);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormSinhVien";
            this.Text = "Nhập sinh viên";
            this.Load += new System.EventHandler(this.FormSinhVien_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.pnlTimLop.ResumeLayout(false);
            this.pnlTimLop.PerformLayout();
            this.pnlLop.ResumeLayout(false);
            this.pnlTimSV.ResumeLayout(false);
            this.pnlTimSV.PerformLayout();
            this.pnlNutLuoi.ResumeLayout(false);
            this.pnlSinhVien.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnThem;
        private System.Windows.Forms.ToolStripButton btnPhucHoi;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripButton btnLamMoi;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlLop;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMALOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENLOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENCS;
        private System.Windows.Forms.Panel pnlTimLop;
        private System.Windows.Forms.Label lblTimLop;
        private System.Windows.Forms.TextBox txtTimLop;
        private System.Windows.Forms.Label lblCoSo;
        private System.Windows.Forms.Splitter splitter;
        private System.Windows.Forms.Panel pnlSinhVien;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMASV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTEN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNGAYSINH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDIACHI;
        private System.Windows.Forms.Panel pnlNutLuoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel pnlTimSV;
        private System.Windows.Forms.Label lblTimSV;
        private System.Windows.Forms.TextBox txtTimSV;
        private System.Windows.Forms.Label lblLopDangChon;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaSV;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblHo;
        private System.Windows.Forms.TextBox txtHo;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblLopSV;
        private System.Windows.Forms.ComboBox cmbLop;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.BindingSource bdsLop;
        private System.Windows.Forms.BindingSource bdsSinhVien;
    }
}
