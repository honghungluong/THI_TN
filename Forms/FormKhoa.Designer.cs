namespace THITN.Forms
{
    partial class FormKhoa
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
            this.lblCoSo = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaKhoa = new System.Windows.Forms.Label();
            this.txtMaKhoa = new System.Windows.Forms.TextBox();
            this.lblTenKhoa = new System.Windows.Forms.Label();
            this.txtTenKhoa = new System.Windows.Forms.TextBox();
            this.lblCoSoKhoa = new System.Windows.Forms.Label();
            this.cmbCoSo = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlNutLuoi = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvKhoa = new System.Windows.Forms.DataGridView();
            this.colMAKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMACS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsKhoa = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlNutLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsKhoa)).BeginInit();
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
            this.lblTieuDe.Text = "NHẬP KHOA";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTim
            // 
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Controls.Add(this.txtTim);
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
            this.lblTim.Text = "Tìm theo tên khoa:";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(140, 7);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(250, 25);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.Loc_Changed);
            // 
            // lblCoSo
            // 
            this.lblCoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCoSo.Location = new System.Drawing.Point(520, 10);
            this.lblCoSo.Name = "lblCoSo";
            this.lblCoSo.Size = new System.Drawing.Size(370, 20);
            this.lblCoSo.Text = "Cơ sở: ...";
            this.lblCoSo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvKhoa
            // 
            this.dgvKhoa.AllowUserToAddRows = false;
            this.dgvKhoa.AllowUserToDeleteRows = false;
            this.dgvKhoa.AutoGenerateColumns = false;
            this.dgvKhoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhoa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMAKH, this.colTENKH, this.colMACS});
            this.dgvKhoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKhoa.Location = new System.Drawing.Point(0, 111);
            this.dgvKhoa.MultiSelect = false;
            this.dgvKhoa.ReadOnly = true;
            this.dgvKhoa.RowHeadersWidth = 25;
            this.dgvKhoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhoa.Name = "dgvKhoa";
            this.dgvKhoa.Size = new System.Drawing.Size(900, 319);
            this.dgvKhoa.TabIndex = 3;
            this.dgvKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvKhoa_KeyDown);
            this.dgvKhoa.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMAKH
            // 
            this.colMAKH.DataPropertyName = "MAKH";
            this.colMAKH.HeaderText = "Mã khoa";
            this.colMAKH.Name = "colMAKH";
            this.colMAKH.FillWeight = 50F;
            this.colMAKH.MaxInputLength = 8;
            // 
            // colTENKH
            // 
            this.colTENKH.DataPropertyName = "TENKH";
            this.colTENKH.HeaderText = "Tên khoa";
            this.colTENKH.Name = "colTENKH";
            this.colTENKH.FillWeight = 150F;
            this.colTENKH.MaxInputLength = 50;
            // 
            // colMACS
            // 
            this.colMACS.DataPropertyName = "MACS";
            this.colMACS.HeaderText = "Cơ sở";
            this.colMACS.Name = "colMACS";
            this.colMACS.FillWeight = 40F;
            this.colMACS.ReadOnly = true;
            // 
            // pnlNutLuoi (nút thao tác ngay bên phải bảng)
            // 
            this.pnlNutLuoi.Controls.Add(this.btnXoa);
            this.pnlNutLuoi.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNutLuoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pnlNutLuoi.Location = new System.Drawing.Point(780, 111);
            this.pnlNutLuoi.Name = "pnlNutLuoi";
            this.pnlNutLuoi.Padding = new System.Windows.Forms.Padding(8);
            this.pnlNutLuoi.Size = new System.Drawing.Size(120, 319);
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
            this.btnXoa.Text = "Xóa khoa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaKhoa);
            this.grpThongTin.Controls.Add(this.txtMaKhoa);
            this.grpThongTin.Controls.Add(this.lblTenKhoa);
            this.grpThongTin.Controls.Add(this.txtTenKhoa);
            this.grpThongTin.Controls.Add(this.lblCoSoKhoa);
            this.grpThongTin.Controls.Add(this.cmbCoSo);
            this.grpThongTin.Controls.Add(this.btnLuu);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpThongTin.Location = new System.Drawing.Point(0, 430);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(900, 120);
            this.grpThongTin.TabIndex = 4;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin khoa";
            // 
            // lblMaKhoa
            // 
            this.lblMaKhoa.AutoSize = true;
            this.lblMaKhoa.Location = new System.Drawing.Point(20, 33);
            this.lblMaKhoa.Name = "lblMaKhoa";
            this.lblMaKhoa.Text = "Mã khoa:";
            // 
            // txtMaKhoa
            // 
            this.txtMaKhoa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaKhoa.Location = new System.Drawing.Point(110, 30);
            this.txtMaKhoa.MaxLength = 8;
            this.txtMaKhoa.Name = "txtMaKhoa";
            this.txtMaKhoa.Size = new System.Drawing.Size(150, 25);
            this.txtMaKhoa.TabIndex = 0;
            this.txtMaKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            this.txtMaKhoa.Validated += new System.EventHandler(this.txtChiTiet_Validated);
            // 
            // lblTenKhoa
            // 
            this.lblTenKhoa.AutoSize = true;
            this.lblTenKhoa.Location = new System.Drawing.Point(290, 33);
            this.lblTenKhoa.Name = "lblTenKhoa";
            this.lblTenKhoa.Text = "Tên khoa:";
            // 
            // txtTenKhoa
            // 
            this.txtTenKhoa.Location = new System.Drawing.Point(370, 30);
            this.txtTenKhoa.MaxLength = 50;
            this.txtTenKhoa.Name = "txtTenKhoa";
            this.txtTenKhoa.Size = new System.Drawing.Size(400, 25);
            this.txtTenKhoa.TabIndex = 1;
            this.txtTenKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            this.txtTenKhoa.Validated += new System.EventHandler(this.txtChiTiet_Validated);
            // 
            // lblCoSoKhoa
            // 
            this.lblCoSoKhoa.AutoSize = true;
            this.lblCoSoKhoa.Location = new System.Drawing.Point(20, 75);
            this.lblCoSoKhoa.Name = "lblCoSoKhoa";
            this.lblCoSoKhoa.Text = "Cơ sở:";
            // 
            // cmbCoSo (TRUONG chọn cơ sở khi thêm khoa; các trường hợp khác chỉ hiển thị)
            // 
            this.cmbCoSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoSo.Enabled = false;
            this.cmbCoSo.Location = new System.Drawing.Point(110, 72);
            this.cmbCoSo.Name = "cmbCoSo";
            this.cmbCoSo.Size = new System.Drawing.Size(200, 25);
            this.cmbCoSo.TabIndex = 2;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(370, 68);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 32);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Thêm mới";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FormKhoa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.dgvKhoa);
            this.Controls.Add(this.pnlNutLuoi);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.pnlTim);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormKhoa";
            this.Text = "Nhập khoa";
            this.Load += new System.EventHandler(this.FormKhoa_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.pnlNutLuoi.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsKhoa)).EndInit();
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
        private System.Windows.Forms.Label lblCoSo;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaKhoa;
        private System.Windows.Forms.TextBox txtMaKhoa;
        private System.Windows.Forms.Label lblTenKhoa;
        private System.Windows.Forms.TextBox txtTenKhoa;
        private System.Windows.Forms.Label lblCoSoKhoa;
        private System.Windows.Forms.ComboBox cmbCoSo;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel pnlNutLuoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMAKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMACS;
        private System.Windows.Forms.BindingSource bdsKhoa;
    }
}
