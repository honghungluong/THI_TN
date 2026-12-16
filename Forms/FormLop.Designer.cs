namespace THITN.Forms
{
    partial class FormLop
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
            this.lblMaLop = new System.Windows.Forms.Label();
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.lblTenLop = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.lblCoSoLop = new System.Windows.Forms.Label();
            this.cmbCoSo = new System.Windows.Forms.ComboBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cmbKhoa = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlNutLuoi = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.colMALOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENLOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENKH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENCS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsLop = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlNutLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).BeginInit();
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
            this.lblTieuDe.Text = "NHẬP LỚP";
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
            this.lblTim.Text = "Tìm theo tên lớp:";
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
            // dgvLop
            // 
            this.dgvLop.AllowUserToAddRows = false;
            this.dgvLop.AllowUserToDeleteRows = false;
            this.dgvLop.AutoGenerateColumns = false;
            this.dgvLop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMALOP, this.colTENLOP, this.colTENKH, this.colTENCS});
            this.dgvLop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLop.Location = new System.Drawing.Point(0, 111);
            this.dgvLop.MultiSelect = false;
            this.dgvLop.ReadOnly = true;
            this.dgvLop.RowHeadersWidth = 25;
            this.dgvLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.Size = new System.Drawing.Size(780, 289);
            this.dgvLop.TabIndex = 3;
            this.dgvLop.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvLop_KeyDown);
            this.dgvLop.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMALOP
            // 
            this.colMALOP.DataPropertyName = "MALOP";
            this.colMALOP.HeaderText = "Mã lớp";
            this.colMALOP.Name = "colMALOP";
            this.colMALOP.FillWeight = 50F;
            // 
            // colTENLOP
            // 
            this.colTENLOP.DataPropertyName = "TENLOP";
            this.colTENLOP.HeaderText = "Tên lớp";
            this.colTENLOP.Name = "colTENLOP";
            this.colTENLOP.FillWeight = 150F;
            // 
            // colTENKH
            // 
            this.colTENKH.DataPropertyName = "TENKH";
            this.colTENKH.HeaderText = "Khoa";
            this.colTENKH.Name = "colTENKH";
            this.colTENKH.FillWeight = 100F;
            // 
            // colTENCS
            // 
            this.colTENCS.DataPropertyName = "TENCS";
            this.colTENCS.HeaderText = "Cơ sở";
            this.colTENCS.Name = "colTENCS";
            this.colTENCS.FillWeight = 50F;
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
            this.btnXoa.Text = "Xóa lớp";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaLop);
            this.grpThongTin.Controls.Add(this.txtMaLop);
            this.grpThongTin.Controls.Add(this.lblTenLop);
            this.grpThongTin.Controls.Add(this.txtTenLop);
            this.grpThongTin.Controls.Add(this.lblCoSoLop);
            this.grpThongTin.Controls.Add(this.cmbCoSo);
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
            this.grpThongTin.Text = "Thông tin lớp";
            // 
            // lblMaLop
            // 
            this.lblMaLop.AutoSize = true;
            this.lblMaLop.Location = new System.Drawing.Point(20, 33);
            this.lblMaLop.Name = "lblMaLop";
            this.lblMaLop.Text = "Mã lớp:";
            // 
            // txtMaLop
            // 
            this.txtMaLop.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaLop.Location = new System.Drawing.Point(100, 30);
            this.txtMaLop.MaxLength = 8;
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.Size = new System.Drawing.Size(150, 25);
            this.txtMaLop.TabIndex = 0;
            this.txtMaLop.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblTenLop
            // 
            this.lblTenLop.AutoSize = true;
            this.lblTenLop.Location = new System.Drawing.Point(280, 33);
            this.lblTenLop.Name = "lblTenLop";
            this.lblTenLop.Text = "Tên lớp:";
            // 
            // txtTenLop
            // 
            this.txtTenLop.Location = new System.Drawing.Point(350, 30);
            this.txtTenLop.MaxLength = 40;
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(400, 25);
            this.txtTenLop.TabIndex = 1;
            this.txtTenLop.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblCoSoLop
            // 
            this.lblCoSoLop.AutoSize = true;
            this.lblCoSoLop.Location = new System.Drawing.Point(20, 75);
            this.lblCoSoLop.Name = "lblCoSoLop";
            this.lblCoSoLop.Text = "Cơ sở:";
            // 
            // cmbCoSo (TRUONG chọn cơ sở khi thêm lớp; các trường hợp khác chỉ hiển thị)
            // 
            this.cmbCoSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoSo.Enabled = false;
            this.cmbCoSo.Location = new System.Drawing.Point(100, 72);
            this.cmbCoSo.Name = "cmbCoSo";
            this.cmbCoSo.Size = new System.Drawing.Size(150, 25);
            this.cmbCoSo.TabIndex = 2;
            this.cmbCoSo.SelectedIndexChanged += new System.EventHandler(this.cmbCoSo_SelectedIndexChanged);
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(280, 75);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Text = "Khoa:";
            // 
            // cmbKhoa (chỉ các khoa thuộc cơ sở đang chọn)
            // 
            this.cmbKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKhoa.Enabled = false;
            this.cmbKhoa.Location = new System.Drawing.Point(350, 72);
            this.cmbKhoa.Name = "cmbKhoa";
            this.cmbKhoa.Size = new System.Drawing.Size(250, 25);
            this.cmbKhoa.TabIndex = 3;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(620, 68);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 32);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Thêm mới";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FormLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.dgvLop);
            this.Controls.Add(this.pnlNutLuoi);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.pnlTim);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormLop";
            this.Text = "Nhập lớp";
            this.Load += new System.EventHandler(this.FormLop_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.pnlNutLuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).EndInit();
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
        private System.Windows.Forms.Label lblMaLop;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.Label lblTenLop;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label lblCoSoLop;
        private System.Windows.Forms.ComboBox cmbCoSo;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cmbKhoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel pnlNutLuoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMALOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENLOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENCS;
        private System.Windows.Forms.BindingSource bdsLop;
    }
}
