namespace THITN.Forms
{
    partial class FormThi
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
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblThongTinSV = new System.Windows.Forms.Label();
            this.lblMonThi = new System.Windows.Forms.Label();
            this.cmbCaThi = new System.Windows.Forms.ComboBox();
            this.btnBatDauThi = new System.Windows.Forms.Button();
            this.lblChiTietCaThi = new System.Windows.Forms.Label();
            this.pnlThongTin.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlThongTin
            //
            this.pnlThongTin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(117)))), ((int)(((byte)(216)))));
            this.pnlThongTin.Controls.Add(this.lblThongTinSV);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThongTin.Location = new System.Drawing.Point(0, 0);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(800, 60);
            this.pnlThongTin.TabIndex = 0;
            //
            // lblThongTinSV
            //
            this.lblThongTinSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThongTinSV.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTinSV.ForeColor = System.Drawing.Color.White;
            this.lblThongTinSV.Location = new System.Drawing.Point(0, 0);
            this.lblThongTinSV.Name = "lblThongTinSV";
            this.lblThongTinSV.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.lblThongTinSV.Size = new System.Drawing.Size(800, 60);
            this.lblThongTinSV.TabIndex = 0;
            this.lblThongTinSV.Text = "Sinh viên:";
            this.lblThongTinSV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMonThi
            //
            this.lblMonThi.AutoSize = true;
            this.lblMonThi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMonThi.Location = new System.Drawing.Point(20, 85);
            this.lblMonThi.Name = "lblMonThi";
            this.lblMonThi.Size = new System.Drawing.Size(58, 19);
            this.lblMonThi.TabIndex = 1;
            this.lblMonThi.Text = "Môn thi";
            //
            // cmbCaThi
            //
            this.cmbCaThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCaThi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCaThi.FormattingEnabled = true;
            this.cmbCaThi.Location = new System.Drawing.Point(100, 81);
            this.cmbCaThi.Name = "cmbCaThi";
            this.cmbCaThi.Size = new System.Drawing.Size(500, 25);
            this.cmbCaThi.TabIndex = 2;
            this.cmbCaThi.SelectedIndexChanged += new System.EventHandler(this.cmbCaThi_SelectedIndexChanged);
            //
            // btnBatDauThi
            //
            this.btnBatDauThi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBatDauThi.Location = new System.Drawing.Point(620, 79);
            this.btnBatDauThi.Name = "btnBatDauThi";
            this.btnBatDauThi.Size = new System.Drawing.Size(160, 30);
            this.btnBatDauThi.TabIndex = 3;
            this.btnBatDauThi.Text = "Bắt đầu thi";
            this.btnBatDauThi.UseVisualStyleBackColor = true;
            this.btnBatDauThi.Click += new System.EventHandler(this.btnBatDauThi_Click);
            //
            // lblChiTietCaThi
            //
            this.lblChiTietCaThi.AutoSize = true;
            this.lblChiTietCaThi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChiTietCaThi.ForeColor = System.Drawing.Color.DimGray;
            this.lblChiTietCaThi.Location = new System.Drawing.Point(100, 115);
            this.lblChiTietCaThi.Name = "lblChiTietCaThi";
            this.lblChiTietCaThi.Size = new System.Drawing.Size(0, 17);
            this.lblChiTietCaThi.TabIndex = 4;
            //
            // FormThi
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblChiTietCaThi);
            this.Controls.Add(this.btnBatDauThi);
            this.Controls.Add(this.cmbCaThi);
            this.Controls.Add(this.lblMonThi);
            this.Controls.Add(this.pnlThongTin);
            this.Name = "FormThi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thi trắc nghiệm";
            this.Load += new System.EventHandler(this.FormThi_Load);
            this.pnlThongTin.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblThongTinSV;
        private System.Windows.Forms.Label lblMonThi;
        private System.Windows.Forms.ComboBox cmbCaThi;
        private System.Windows.Forms.Button btnBatDauThi;
        private System.Windows.Forms.Label lblChiTietCaThi;
    }
}
