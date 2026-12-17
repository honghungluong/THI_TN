namespace THITN.Forms
{
    partial class FormMonHoc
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
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaMon = new System.Windows.Forms.Label();
            this.txtMaMon = new System.Windows.Forms.TextBox();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.pnlNutLuoi = new System.Windows.Forms.Panel();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvMonHoc = new System.Windows.Forms.DataGridView();
            this.colMAMH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENMH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsMonHoc = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.pnlNutLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsMonHoc)).BeginInit();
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
            this.lblTieuDe.Text = "MÔN HỌC";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTim
            // 
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Controls.Add(this.txtTim);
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
            this.lblTim.Text = "Tìm theo tên môn:";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(140, 7);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(250, 25);
            this.txtTim.TabIndex = 0;
            this.txtTim.TextChanged += new System.EventHandler(this.Loc_Changed);
            // 
            // dgvMonHoc
            // 
            this.dgvMonHoc.AllowUserToAddRows = false;
            this.dgvMonHoc.AllowUserToDeleteRows = false;
            this.dgvMonHoc.AutoGenerateColumns = false;
            this.dgvMonHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMonHoc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMAMH, this.colTENMH});
            this.dgvMonHoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMonHoc.Location = new System.Drawing.Point(0, 111);
            this.dgvMonHoc.MultiSelect = false;
            this.dgvMonHoc.ReadOnly = true;
            this.dgvMonHoc.RowHeadersWidth = 25;
            this.dgvMonHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMonHoc.Name = "dgvMonHoc";
            this.dgvMonHoc.Size = new System.Drawing.Size(900, 319);
            this.dgvMonHoc.TabIndex = 3;
            this.dgvMonHoc.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvMonHoc_KeyDown);
            this.dgvMonHoc.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(THITN.Forms.TroGiupNhapLieu.dgv_DataError);
            // 
            // colMAMH
            // 
            this.colMAMH.DataPropertyName = "MAMH";
            this.colMAMH.HeaderText = "Mã môn";
            this.colMAMH.Name = "colMAMH";
            this.colMAMH.FillWeight = 50F;
            this.colMAMH.MaxInputLength = 5;
            // 
            // colTENMH
            // 
            this.colTENMH.DataPropertyName = "TENMH";
            this.colTENMH.HeaderText = "Tên môn";
            this.colTENMH.Name = "colTENMH";
            this.colTENMH.FillWeight = 150F;
            this.colTENMH.MaxInputLength = 40;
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
            this.btnXoa.Text = "Xóa môn";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblMaMon);
            this.grpThongTin.Controls.Add(this.txtMaMon);
            this.grpThongTin.Controls.Add(this.lblTenMon);
            this.grpThongTin.Controls.Add(this.txtTenMon);
            this.grpThongTin.Controls.Add(this.btnLuu);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpThongTin.Location = new System.Drawing.Point(0, 470);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(900, 80);
            this.grpThongTin.TabIndex = 4;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin môn học";
            // 
            // lblMaMon
            // 
            this.lblMaMon.AutoSize = true;
            this.lblMaMon.Location = new System.Drawing.Point(20, 33);
            this.lblMaMon.Name = "lblMaMon";
            this.lblMaMon.Text = "Mã môn:";
            // 
            // txtMaMon
            // 
            this.txtMaMon.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaMon.Location = new System.Drawing.Point(110, 30);
            this.txtMaMon.MaxLength = 5;
            this.txtMaMon.Name = "txtMaMon";
            this.txtMaMon.Size = new System.Drawing.Size(150, 25);
            this.txtMaMon.TabIndex = 0;
            this.txtMaMon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // lblTenMon
            // 
            this.lblTenMon.AutoSize = true;
            this.lblTenMon.Location = new System.Drawing.Point(290, 33);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Text = "Tên môn:";
            // 
            // txtTenMon
            // 
            this.txtTenMon.Location = new System.Drawing.Point(370, 30);
            this.txtTenMon.MaxLength = 40;
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.Size = new System.Drawing.Size(260, 25);
            this.txtTenMon.TabIndex = 1;
            this.txtTenMon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtChiTiet_KeyDown);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(650, 27);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(130, 32);
            this.btnLuu.TabIndex = 2;
            this.btnLuu.Text = "Thêm mới";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FormMonHoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.dgvMonHoc);
            this.Controls.Add(this.pnlNutLuoi);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.pnlTim);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormMonHoc";
            this.Text = "Môn học";
            this.Load += new System.EventHandler(this.FormMonHoc_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.pnlNutLuoi.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonHoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsMonHoc)).EndInit();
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
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaMon;
        private System.Windows.Forms.TextBox txtMaMon;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel pnlNutLuoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvMonHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMAMH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENMH;
        private System.Windows.Forms.BindingSource bdsMonHoc;
    }
}
