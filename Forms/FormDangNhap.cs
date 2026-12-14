using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THITN.Forms
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        // Nạp danh sách phân mảnh từ CSDL gốc (publisher)
        private bool NapDanhSachCoSo()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection c = new SqlConnection(Program.connstr_publisher))
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM V_DS_PHANMANH", c))
                {
                    da.Fill(dt);
                }
                if (dt.Rows.Count == 0)
                {
                    HienLoi("Không có phân mảnh nào trong V_DS_PHANMANH.");
                    return false;
                }
                // Tên hiển thị: "Cơ sở 1", "Cơ sở 2", ... lấy từ đuôi SERVERx của tên instance
                dt.Columns.Add("TENHIENTHI", typeof(string));
                foreach (DataRow r in dt.Rows)
                {
                    string ten = r["TENSERVER"].ToString();
                    int i = ten.LastIndexOf('\\');
                    string tail = i >= 0 ? ten.Substring(i + 1) : ten;
                    r["TENHIENTHI"] = System.Text.RegularExpressions.Regex.Replace(
                        tail, @"^server\s*(\d+)$", "Cơ sở $1",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                }
                Program.bds_dspm.DataSource = dt;
                cmbCoSo.DisplayMember = "TENHIENTHI";
                cmbCoSo.ValueMember = "TENSERVER";
                cmbCoSo.DataSource = Program.bds_dspm;
                cmbCoSo.SelectedIndex = 0;
                return true;
            }
            catch (Exception ex)
            {
                HienLoi("Lỗi kết nối về CSDL gốc!\n" + ex.Message);
                return false;
            }
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            if (!NapDanhSachCoSo())
                btnDangNhap.Enabled = false;
            CapNhatNhanVaiTro();
        }

        private void cmbCoSo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCoSo.SelectedValue is string)
                Program.servername = (string)cmbCoSo.SelectedValue;
        }

        private void rdoVaiTro_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatNhanVaiTro();
        }

        private void CapNhatNhanVaiTro()
        {
            lblLogin.Text = rdoSinhVien.Checked ? "Mã SV" : "Login";
            txtLogin.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPass.Text; // không Trim mật khẩu

            if (login.Length == 0 || pass.Length == 0)
            {
                MessageBox.Show("Login và mật khẩu không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (login.Length == 0 ? txtLogin : txtPass).Focus();
                return;
            }
            if (cmbCoSo.SelectedValue == null)
            {
                HienLoi("Vui lòng chọn cơ sở.");
                return;
            }

            Program.servername = cmbCoSo.SelectedValue.ToString();
            Program.mlogin = login;
            Program.password = pass;

            Cursor = Cursors.WaitCursor;
            btnDangNhap.Enabled = false;
            try
            {
                if (Program.KetNoi() == 0) return;
                Program.mChinhanh = cmbCoSo.SelectedIndex;

                using (SqlCommand cmd = new SqlCommand("EXEC SP_DANGNHAP @login", Program.conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read() || reader.IsDBNull(0))
                        {
                            HienLoi("Login không có quyền truy cập dữ liệu!\nXem lại login và password.");
                            return;
                        }
                        Program.username = reader.GetString(0);
                        Program.mHoten = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        Program.mGroup = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    }
                }
            }
            catch (SqlException ex)
            {
                HienLoi("Lỗi đăng nhập:\n" + ex.Message);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDangNhap.Enabled = true;
            }

            // Mở form chính; khi form chính đóng thì thoát ứng dụng
            Hide();
            using (FormMain fMain = new FormMain())
                fMain.ShowDialog();
            Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static void HienLoi(string msg)
        {
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
