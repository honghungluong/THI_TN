namespace THITN.Forms
{
    partial class FormGiangVien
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
            this.pnlTim = new System.Windows.Forms.Panel();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblLocKhoa = new System.Windows.Forms.Label();
            this.cmbLocKhoa = new System.Windows.Forms.ComboBox();
            this.lblCoSo = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaGV = new System.Windows.Forms.Label();
            this.txtMaGV = new System.Windows.Forms.TextBox();
            this.lblHo = new System.Windows.Forms.Label();
            this.txtHo = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cmbKhoa = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlNutLuoi = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvGV = new System.Windows.Forms.DataGridView();
            this.colMAGV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDIACHI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsGV = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlNutLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGV)).BeginInit();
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
            this.toolStrip.Size = new System.Drawing.Size(900, 26);
            this.toolStrip.TabIndex = 0;
            // 
            // btnThem
            // 
            this.btnThem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnThem.Name = "btnThem";
            this.btnThem.Text = "Thêm";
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
            this.lblTieuDe.Size = new System.Drawing.Size(900, 45);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "GIẢNG VIÊN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTim
            // 
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Controls.Add(this.txtTim);
            this.pnlTim.Controls.Add(this.lblLocKhoa);
            this.pnlTim.Controls.Add(this.cmbLocKhoa);
            this.pnlTim.Controls.Add(this.lblCoSo);
            this.pnlTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pnlTim.Location = new System.Drawing.Point(0, 71);
            this.pnlTim.Name = "pnlTim";
            this.pnlTim.Size = new System.Drawing.Size(900, 40);
            this.pnlTim.TabIndex = 2;
            // 
            // lblTim
            // 
            this.lblTim.AutoSize = true;
            this.lblTim.Location = new System.Drawing.Point(12, 10);
            this.lblTim.Name = "lblTim";
            this.lblTim.Text = "Tìm theo họ tên:";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(130, 7);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(220, 25);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.Loc_Changed);
            // 
            // lblLocKhoa
            // 
            this.lblLocKhoa.AutoSize = true;
            this.lblLocKhoa.Location = new System.Drawing.Point(370, 10);
            this.lblLocKhoa.Name = "lblLocKhoa";
            this.lblLocKhoa.Text = "Khoa:";
            // 
            // cmbLocKhoa
            // 
            this.cmbLocKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocKhoa.Location = new System.Drawing.Point(415, 7);
            this.cmbLocKhoa.Name = "cmbLocKhoa";
            this.cmbLocKhoa.Size = new System.Drawing.Size(220, 25);
            this.cmbLocKhoa.TabIndex = 1;
            this.cmbLocKhoa.SelectedIndexChanged += new System.EventHandler(this.Loc_Changed);
            // 
            // lblCoSo
            // 
            this.lblCoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCoSo.Location = new System.Drawing.Point(650, 10);
            this.lblCoSo.Name = "lblCoSo";
            this.lblCoSo.Size = new System.Drawing.Size(240, 20);
            this.lblCoSo.Text = "Cơ sở: ...";
            this.lblCoSo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvGV
            // 
            this.dgvGV.AllowUserToAddRows = false;
            this.dgvGV.AllowUserToDeleteRows = false;
            this.dgvGV.AutoGenerateColumns = false;
            this.dgvGV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMAGV, this.colHO, this.colTEN, this.colDIACHI, this.colTENKH});
            this.dgvGV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGV.Location = new System.Drawing.Point(0, 111);
            this.dgvGV.MultiSelect = false;
            this.dgvGV.ReadOnly = true;
            this.dgvGV.RowHeadersWidth = 25;
            this.dgvGV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGV.Name = "dgvGV";
            this.dgvGV.Size = new System.Drawing.Size(780, 289);
            this.dgvGV.TabIndex = 3;
            this.dgvGV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvGV_KeyDown);
            this.dgvGV.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMAGV
            // 
            this.colMAGV.DataPropertyName = "MAGV";
            this.colMAGV.HeaderText = "Mã GV";
            this.colMAGV.Name = "colMAGV";
            this.colMAGV.FillWeight = 50F;
            // 
            // colHO
            // 
            this.colHO.DataPropertyName = "HO";
            this.colHO.HeaderText = "Họ";
            this.colHO.Name = "colHO";
            this.colHO.FillWeight = 100F;
            // 
            // colTEN
            // 
            this.colTEN.DataPropertyName = "TEN";
            this.colTEN.HeaderText = "Tên";
            this.colTEN.Name = "colTEN";
            this.colTEN.FillWeight = 60F;
            // 
            // colTENKH
            // 
            this.colTENKH.DataPropertyName = "TENKH";
            this.colTENKH.HeaderText = "Khoa";
            this.colTENKH.Name = "colTENKH";
            this.colTENKH.FillWeight = 100F;
            // 
            // colDIACHI
            // 
            this.colDIACHI.DataPropertyName = "DIACHI";
            this.colDIACHI.HeaderText = "Địa chỉ";
            this.colDIACHI.Name = "colDIACHI";
            this.colDIACHI.FillWeight = 160F;
            // 
            // pnlNutLuoi (nút thao tác ngay bên phải bảng)
            // 
            this.pnlNutLuoi.Controls.Add(this.btnXoa);
            this.pnlNutLuoi.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNutLuoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pnlNutLuoi.Location = new System.Drawing.Point(780, 111);
            this.pnlNutLuoi.Name = "pnlNutLuoi";
            this.pnlNutLuoi.Padding = new System.Windows.Forms.Padding(8);
            this.pnlNutLuoi.Size = new System.Drawing.Size(120, 289);
            this.pnlNutLuoi.TabIndex = 5;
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
            this.btnXoa.Text = "Xóa GV";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaGV);
            this.grpThongTin.Controls.Add(this.txtMaGV);
            this.grpThongTin.Controls.Add(this.lblHo);
            this.grpThongTin.Controls.Add(this.txtHo);
            this.grpThongTin.Controls.Add(this.lblTen);
            this.grpThongTin.Controls.Add(this.txtTen);
            this.grpThongTin.Controls.Add(this.lblDiaChi);
            this.grpThongTin.Controls.Add(this.txtDiaChi);
            this.grpThongTin.Controls.Add(this.lblKhoa);
            this.grpThongTin.Controls.Add(this.cmbKhoa);
            this.grpThongTin.Controls.Add(this.btnLuu);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpThongTin.Location = new System.Drawing.Point(0, 400);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(900, 150);
            this.grpThongTin.TabIndex = 4;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin giảng viên";
            // 
            // lblMaGV
            // 
            this.lblMaGV.AutoSize = true;
            this.lblMaGV.Location = new System.Drawing.Point(20, 33);
            this.lblMaGV.Name = "lblMaGV";
            this.lblMaGV.Text = "Mã GV:";
            // 
            // txtMaGV
            // 
            this.txtMaGV.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaGV.Location = new System.Drawing.Point(100, 30);
            this.txtMaGV.MaxLength = 8;
            this.txtMaGV.Name = "txtMaGV";
            this.txtMaGV.Size = new System.Drawing.Size(150, 25);
            this.txtMaGV.TabIndex = 0;
            this.txtMaGV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblHo
            // 
            this.lblHo.AutoSize = true;
            this.lblHo.Location = new System.Drawing.Point(270, 33);
            this.lblHo.Name = "lblHo";
            this.lblHo.Text = "Họ:";
            // 
            // txtHo
            // 
            this.txtHo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtHo.Location = new System.Drawing.Point(310, 30);
            this.txtHo.MaxLength = 40;
            this.txtHo.Name = "txtHo";
            this.txtHo.Size = new System.Drawing.Size(240, 25);
            this.txtHo.TabIndex = 1;
            this.txtHo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(575, 33);
            this.lblTen.Name = "lblTen";
            this.lblTen.Text = "Tên:";
            // 
            // txtTen
            // 
            this.txtTen.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTen.Location = new System.Drawing.Point(620, 30);
            this.txtTen.MaxLength = 40;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(150, 25);
            this.txtTen.TabIndex = 2;
            this.txtTen.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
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
            this.txtDiaChi.Location = new System.Drawing.Point(100, 72);
            this.txtDiaChi.MaxLength = 50;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(300, 25);
            this.txtDiaChi.TabIndex = 3;
            this.txtDiaChi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(420, 75);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Text = "Khoa:";
            // 
            // cmbKhoa (chỉ các khoa thuộc cơ sở đang kết nối)
            // 
            this.cmbKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKhoa.Enabled = false;
            this.cmbKhoa.Location = new System.Drawing.Point(470, 72);
            this.cmbKhoa.Name = "cmbKhoa";
            this.cmbKhoa.Size = new System.Drawing.Size(200, 25);
            this.cmbKhoa.TabIndex = 4;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(690, 68);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 32);
            this.btnLuu.TabIndex = 5;
            this.btnLuu.Text = "Thêm mới";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FormGiangVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.dgvGV);
            this.Controls.Add(this.pnlNutLuoi);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.pnlTim);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormGiangVien";
            this.Text = "Giảng viên";
            this.Load += new System.EventHandler(this.FormGiangVien_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlNutLuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsGV)).EndInit();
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
        private System.Windows.Forms.Panel pnlTim;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblLocKhoa;
        private System.Windows.Forms.ComboBox cmbLocKhoa;
        private System.Windows.Forms.Label lblCoSo;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaGV;
        private System.Windows.Forms.TextBox txtMaGV;
        private System.Windows.Forms.Label lblHo;
        private System.Windows.Forms.TextBox txtHo;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cmbKhoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel pnlNutLuoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvGV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMAGV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTEN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDIACHI;
        private System.Windows.Forms.BindingSource bdsGV;
    }
}
