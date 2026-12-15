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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.btnThem = new System.Windows.Forms.ToolStripButton();
            this.btnXoa = new System.Windows.Forms.ToolStripButton();
            this.btnPhucHoi = new System.Windows.Forms.ToolStripButton();
            this.btnGhi = new System.Windows.Forms.ToolStripButton();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnLamMoi = new System.Windows.Forms.ToolStripButton();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.colMALOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTENLOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMAKH = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lblLop = new System.Windows.Forms.Label();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.colMASV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNGAYSINH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDIACHI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSinhVien = new System.Windows.Forms.Label();
            this.bdsLop = new System.Windows.Forms.BindingSource(this.components);
            this.bdsSinhVien = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsSinhVien)).BeginInit();
            this.SuspendLayout();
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
            this.lblTieuDe.Text = "SINH VIÊN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // toolStrip
            // 
            this.toolStrip.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnThem,
            this.btnXoa,
            this.btnPhucHoi,
            this.btnGhi,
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
            this.btnThem.Size = new System.Drawing.Size(47, 23);
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(36, 23);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnPhucHoi
            // 
            this.btnPhucHoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPhucHoi.Name = "btnPhucHoi";
            this.btnPhucHoi.Size = new System.Drawing.Size(66, 23);
            this.btnPhucHoi.Text = "Phục hồi";
            this.btnPhucHoi.Click += new System.EventHandler(this.btnPhucHoi_Click);
            // 
            // btnGhi
            // 
            this.btnGhi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(34, 23);
            this.btnGhi.Text = "Ghi";
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(6, 26);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(66, 23);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 71);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.dgvLop);
            this.splitContainer.Panel1.Controls.Add(this.lblLop);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.dgvSinhVien);
            this.splitContainer.Panel2.Controls.Add(this.lblSinhVien);
            this.splitContainer.Size = new System.Drawing.Size(900, 479);
            this.splitContainer.SplitterDistance = 199;
            this.splitContainer.TabIndex = 2;
            // 
            // dgvLop
            // 
            this.dgvLop.AllowUserToAddRows = false;
            this.dgvLop.AllowUserToDeleteRows = false;
            this.dgvLop.AutoGenerateColumns = false;
            this.dgvLop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLop.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMALOP,
            this.colTENLOP,
            this.colMAKH});
            this.dgvLop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLop.Location = new System.Drawing.Point(0, 24);
            this.dgvLop.MultiSelect = false;
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLop.Size = new System.Drawing.Size(900, 175);
            this.dgvLop.TabIndex = 0;
            this.dgvLop.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgv_CellBeginEdit);
            this.dgvLop.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgvLop.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_DataError);
            this.dgvLop.Enter += new System.EventHandler(this.dgv_Enter);
            // 
            // colMALOP
            // 
            this.colMALOP.DataPropertyName = "MALOP";
            this.colMALOP.MaxInputLength = 8;
            this.colMALOP.HeaderText = "Mã lớp";
            this.colMALOP.Name = "colMALOP";
            // 
            // colTENLOP
            // 
            this.colTENLOP.DataPropertyName = "TENLOP";
            this.colTENLOP.MaxInputLength = 40;
            this.colTENLOP.HeaderText = "Tên lớp";
            this.colTENLOP.Name = "colTENLOP";
            // 
            // colMAKH
            // 
            this.colMAKH.DataPropertyName = "MAKH";
            this.colMAKH.HeaderText = "Khoa";
            this.colMAKH.Name = "colMAKH";
            // 
            // lblLop
            // 
            this.lblLop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLop.Location = new System.Drawing.Point(0, 0);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(900, 24);
            this.lblLop.TabIndex = 1;
            this.lblLop.Text = "Danh sách lớp";
            this.lblLop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.AllowUserToAddRows = false;
            this.dgvSinhVien.AllowUserToDeleteRows = false;
            this.dgvSinhVien.AutoGenerateColumns = false;
            this.dgvSinhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMASV,
            this.colHO,
            this.colTEN,
            this.colNGAYSINH,
            this.colDIACHI});
            this.dgvSinhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSinhVien.Location = new System.Drawing.Point(0, 24);
            this.dgvSinhVien.MultiSelect = false;
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvSinhVien.Size = new System.Drawing.Size(900, 252);
            this.dgvSinhVien.TabIndex = 0;
            this.dgvSinhVien.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgv_CellBeginEdit);
            this.dgvSinhVien.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgvSinhVien.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_DataError);
            this.dgvSinhVien.Enter += new System.EventHandler(this.dgv_Enter);
            // 
            // colMASV
            // 
            this.colMASV.DataPropertyName = "MASV";
            this.colMASV.FillWeight = 60F;
            this.colMASV.MaxInputLength = 8;
            this.colMASV.HeaderText = "Mã SV";
            this.colMASV.Name = "colMASV";
            // 
            // colHO
            // 
            this.colHO.DataPropertyName = "HO";
            this.colHO.MaxInputLength = 40;
            this.colHO.HeaderText = "Họ";
            this.colHO.Name = "colHO";
            // 
            // colTEN
            // 
            this.colTEN.DataPropertyName = "TEN";
            this.colTEN.FillWeight = 60F;
            this.colTEN.MaxInputLength = 10;
            this.colTEN.HeaderText = "Tên";
            this.colTEN.Name = "colTEN";
            // 
            // colNGAYSINH
            // 
            this.colNGAYSINH.DataPropertyName = "NGAYSINH";
            this.colNGAYSINH.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.colNGAYSINH.FillWeight = 70F;
            this.colNGAYSINH.HeaderText = "Ngày sinh (dd/MM/yyyy)";
            this.colNGAYSINH.Name = "colNGAYSINH";
            // 
            // colDIACHI
            // 
            this.colDIACHI.DataPropertyName = "DIACHI";
            this.colDIACHI.FillWeight = 150F;
            this.colDIACHI.MaxInputLength = 200;
            this.colDIACHI.HeaderText = "Địa chỉ";
            this.colDIACHI.Name = "colDIACHI";
            // 
            // lblSinhVien
            // 
            this.lblSinhVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSinhVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSinhVien.Location = new System.Drawing.Point(0, 0);
            this.lblSinhVien.Name = "lblSinhVien";
            this.lblSinhVien.Size = new System.Drawing.Size(900, 24);
            this.lblSinhVien.TabIndex = 1;
            this.lblSinhVien.Text = "Sinh viên của lớp đang chọn";
            this.lblSinhVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.toolStrip);
            this.Name = "FormSinhVien";
            this.Text = "Nhập sinh viên";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSinhVien_FormClosing);
            this.Load += new System.EventHandler(this.FormSinhVien_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnThem;
        private System.Windows.Forms.ToolStripButton btnXoa;
        private System.Windows.Forms.ToolStripButton btnPhucHoi;
        private System.Windows.Forms.ToolStripButton btnGhi;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripButton btnLamMoi;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMALOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTENLOP;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMAKH;
        private System.Windows.Forms.Label lblSinhVien;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMASV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHO;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTEN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNGAYSINH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDIACHI;
        private System.Windows.Forms.BindingSource bdsLop;
        private System.Windows.Forms.BindingSource bdsSinhVien;
    }
}
