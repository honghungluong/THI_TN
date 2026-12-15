using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM v_GetCoSo", c))
                {
                    da.Fill(dt);
                }
                if (dt.Rows.Count == 0)
                {
                    HienLoi("Không có phân mảnh nào trong v_GetCoSo.");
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

        // Chỉ rdoGiangVien gắn sự kiện này nên mỗi lần chuyển vai trò chạy đúng 1 lần
        private void rdoVaiTro_CheckedChanged(object sender, EventArgs e)
        {
            HuyTraCuuSinhVien();   // về bước 1 trước, để txtLogin_TextChanged không reset lần nữa
            txtLogin.Clear();
            txtPass.Clear();
            CapNhatNhanVaiTro();   // cập nhật nhãn, ẩn/hiện ô và focus txtLogin
        }

        // Sinh viên đăng nhập 2 bước:
        //  Bước 1 (nút "Đăng nhập"): tra cứu mã SV, hiện thông tin SV bên dưới ô Mã SV,
        //          nút đổi thành "Vào thi".
        //  Bước 2 (nút "Vào thi")  : mở FormThi.
        private bool daTraCuuSV = false;

        // Sửa mã SV sau khi đã tra cứu -> quay về bước 1
        private void txtLogin_TextChanged(object sender, EventArgs e)
        {
            if ((daTraCuuSV || lblThongTinSV.Visible) && txtLogin.Text.Trim() != Program.mMaSV)
                HuyTraCuuSinhVien();
        }

        // Quay về bước 1: ẩn thông tin SV, nút trở lại "Đăng nhập", bỏ dữ liệu SV đã tra cứu
        private void HuyTraCuuSinhVien()
        {
            if (!daTraCuuSV && !lblThongTinSV.Visible) return;
            daTraCuuSV = false;
            lblThongTinSV.Visible = false;
            lblThongTinSV.Text = "";
            lblCanhBaoSV.Visible = false;
            lblCanhBaoSV.Text = "";
            btnDangNhap.Text = "Đăng nhập";
            Program.mMaSV = "";
            Program.dtCaThi = null;
            if (Program.conn.State == ConnectionState.Open) Program.conn.Close();
        }

        private void CapNhatNhanVaiTro()
        {
            bool laSinhVien = rdoSinhVien.Checked;
            lblTitle.Text = laSinhVien ? "THI TRẮC NGHIỆM" : "QUẢN LÝ THI TRẮC NGHIỆM";
            lblLogin.Text = laSinhVien ? "Mã SV" : "Login";
            // Sinh viên không cần chọn cơ sở: app tự tìm server theo mã SV
            lblCoSo.Visible = !laSinhVien;
            cmbCoSo.Visible = !laSinhVien;
            // Sinh viên chỉ nhập mã SV, không nhập mật khẩu (app dùng login chung SINHVIEN)
            lblPass.Visible = !laSinhVien;
            txtPass.Visible = !laSinhVien;
            chkHienMatKhau.Visible = !laSinhVien;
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
            bool laSinhVien = rdoSinhVien.Checked;

            if (login.Length == 0 || (!laSinhVien && pass.Length == 0))
            {
                MessageBox.Show(laSinhVien ? "Vui lòng nhập mã sinh viên!" : "Login và mật khẩu không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (login.Length == 0 ? txtLogin : txtPass).Focus();
                return;
            }

            // Một nút đăng nhập, chia 2 luồng: Sinh viên / Giảng viên
            if (laSinhVien)
            {
                if (!daTraCuuSV)
                {
                    // Bước 1: tra cứu sinh viên, hiện thông tin, đổi nút thành "Vào thi"
                    if (!DangNhapSinhVien(login)) return;
                    lblThongTinSV.Text = "Họ tên: " + Program.mHoten + Environment.NewLine
                        + "Mã SV: " + Program.mMaSV + "   |   Lớp: " + Program.mLop;
                    //+ Environment.NewLine"Cơ sở: " + Program.mTenCoSo + Environment.NewLine
                    //+ "Ca thi hôm nay: " + Program.dtCaThi.Rows.Count;
                    lblThongTinSV.Visible = true;
                    if (Program.dtCaThi.Rows.Count == 0)
                    {
                        // Không có ca thi: hiện thông tin + dòng đỏ, nút vẫn là "Đăng nhập"
                        lblCanhBaoSV.Text = "! Không có ca thi nào hôm nay (hoặc bạn đã hoàn thành bài thi)";
                        lblCanhBaoSV.Visible = true;
                        txtLogin.Focus();
                        return;
                    }
                    // Có ca thi: dòng đỏ nhắc sinh viên bấm "Vào thi"
                    int soCa = Program.dtCaThi.Rows.Count;
                    lblCanhBaoSV.Text = soCa == 1
                        ? "! Bạn có ca thi hôm nay. Hãy bấm nút Vào thi"
                        : "! Bạn có " + soCa + " ca thi hôm nay. Hãy bấm nút Vào thi";
                    lblCanhBaoSV.Visible = true;
                    btnDangNhap.Text = "Vào thi";
                    daTraCuuSV = true;
                    btnDangNhap.Focus();
                    return;
                }

                // Bước 2: Sinh viên -> FormThi; thi xong (đóng FormThi) thì quay lại form
                // đăng nhập ở bước 1 cho sinh viên tiếp theo
                Screen manHinhThi = Screen.FromControl(this);
                Hide();
                using (FormThi fThi = new FormThi())
                {
                    DatGiuaManHinh(fThi, manHinhThi); // mở trên cùng màn hình với form đăng nhập
                    fThi.ShowDialog();
                }
                HuyTraCuuSinhVien();
                txtLogin.Clear();
                Show();
                txtLogin.Focus();
                return;
            }

            if (!DangNhapGiangVien(login, pass)) return;

            // Giảng viên -> FormMain. Đăng xuất (menu Hệ thống) thì quay lại form đăng nhập;
            // đóng FormMain bằng nút X hoặc menu Thoát thì thoát ứng dụng
            // FormMain mở phóng to trên CÙNG màn hình với form đăng nhập (máy nhiều màn hình)
            Screen manHinh = Screen.FromControl(this);
            Hide();
            bool dangXuat;
            using (FormMain fMain = new FormMain())
            {
                fMain.WindowState = FormWindowState.Normal;
                fMain.StartPosition = FormStartPosition.Manual;
                fMain.Bounds = manHinh.WorkingArea;
                fMain.Load += (s, ev) => fMain.WindowState = FormWindowState.Maximized;
                fMain.ShowDialog();
                dangXuat = fMain.DangXuat;
                manHinh = Screen.FromControl(fMain); // quay lại đăng nhập trên màn hình FormMain đang ở
            }
            if (!dangXuat)
            {
                Close();
                return;
            }
            if (Program.conn.State == ConnectionState.Open) Program.conn.Close();
            Program.username = Program.mHoten = Program.mGroup = "";
            txtPass.Clear();
            DatGiuaManHinh(this, manHinh);
            Show();
            txtPass.Focus();
        }

        // Đặt form f ở giữa vùng làm việc của màn hình sc
        private static void DatGiuaManHinh(Form f, Screen sc)
        {
            Rectangle vung = sc.WorkingArea;
            f.StartPosition = FormStartPosition.Manual;
            f.Location = new Point(vung.Left + Math.Max(0, (vung.Width - f.Width) / 2),
                                   vung.Top + Math.Max(0, (vung.Height - f.Height) / 2));
        }

        // Luồng Giảng viên: chọn cơ sở -> kết nối bằng login/password của GV -> SP_DANGNHAP
        private bool DangNhapGiangVien(string login, string pass)
        {
            if (cmbCoSo.SelectedValue == null)
            {
                HienLoi("Vui lòng chọn cơ sở.");
                return false;
            }

            Program.servername = cmbCoSo.SelectedValue.ToString();
            Program.mlogin = login;
            Program.password = pass;

            Cursor = Cursors.WaitCursor;
            btnDangNhap.Enabled = false;
            try
            {
                if (Program.KetNoi() == 0) return false;
                Program.mChinhanh = cmbCoSo.SelectedIndex;

                // SP_DANGNHAP không có tham số: SP tự lấy USER_NAME() / role của chính kết nối này.
                // Kết quả: TENLOGIN, USERNAME (= MAGV), HOTEN, TENNHOM (TRUONG / COSO / GIANGVIEN)
                using (SqlCommand cmd = new SqlCommand("dbo.SP_DANGNHAP", Program.conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read() || reader["HOTEN"] == DBNull.Value || reader["TENNHOM"] == DBNull.Value)
                        {
                            HienLoi("Login không có quyền truy cập dữ liệu!\nXem lại login và password.");
                            return false;
                        }
                        Program.username = reader["USERNAME"].ToString().Trim();
                        Program.mHoten = reader["HOTEN"].ToString().Trim();
                        Program.mGroup = reader["TENNHOM"].ToString().Trim();
                    }
                }
            }
            catch (SqlException ex)
            {
                HienLoi("Lỗi đăng nhập:\n" + ex.Message);
                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDangNhap.Enabled = true;
            }
            return true;
        }

        // Luồng Sinh viên (theo cách làm của project tham khảo THITN):
        //  - Không chọn cơ sở, không nhập mật khẩu: app dùng login chung SINHVIEN
        //    (Program.sinhvienLogin / sinhvienPassword).
        //  1. Kết nối SERVER0 (publisher), gọi sp_TimServerSinhVien để biết sinh viên
        //     thuộc lớp nào, cơ sở nào, phân mảnh nằm ở server nào.
        //  2. Kết nối lại sang server của cơ sở đó.
        //  3. Lấy các ca thi HÔM NAY của lớp mà sinh viên CHƯA thi (chưa có trong BANGDIEM).
        //     Không có ca thi -> báo và ở lại form đăng nhập.
        private bool DangNhapSinhVien(string masv)
        {
            Program.mlogin = Program.sinhvienLogin;
            Program.password = Program.sinhvienPassword;
            Program.servername = Program.sinhvienServerName; // SERVER0

            Cursor = Cursors.WaitCursor;
            btnDangNhap.Enabled = false;
            try
            {
                if (Program.KetNoi() == 0) return false;

                string tenServer, hoTen, maSV, maLop, tenCoSo;
                using (SqlCommand cmd = new SqlCommand("dbo.sp_TimServerSinhVien", Program.conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@masv", masv);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            HienLoi("Không tìm thấy sinh viên [" + masv + "]!");
                            return false;
                        }
                        maSV = reader["MASV"].ToString().Trim();
                        hoTen = (reader["HO"].ToString().Trim() + " " + reader["TEN"].ToString().Trim()).Trim();
                        maLop = reader["MALOP"].ToString().Trim();
                        tenCoSo = reader["TENCS"].ToString().Trim();
                        tenServer = reader["TENSERVER"].ToString();
                    }
                }

                // Kết nối sang server phân mảnh của cơ sở sinh viên
                Program.servername = tenServer;
                if (Program.KetNoi() == 0) return false;

                // Các ca thi hôm nay của lớp mà sinh viên chưa thi
                DataTable dtCaThi = new DataTable();
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT DK.MAMH, RTRIM(MH.TENMH) AS TENMH, DK.LAN, DK.NGAYTHI, DK.TRINHDO,
                           DK.SOCAUTHI, DK.THOIGIAN
                    FROM dbo.GIAOVIEN_DANGKY DK
                    INNER JOIN dbo.MONHOC MH ON DK.MAMH = MH.MAMH
                    WHERE DK.MALOP = @malop
                      AND CAST(DK.NGAYTHI AS DATE) = CAST(GETDATE() AS DATE)
                      AND NOT EXISTS (SELECT 1 FROM dbo.BANGDIEM BD
                                      WHERE BD.MASV = @masv AND BD.MAMH = DK.MAMH AND BD.LAN = DK.LAN)",
                    Program.conn))
                {
                    cmd.Parameters.AddWithValue("@malop", maLop);
                    cmd.Parameters.AddWithValue("@masv", maSV);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dtCaThi);
                }

                // Không có ca thi: vẫn trả về true để hiện thông tin SV, kèm dòng cảnh báo đỏ
                // (btnDangNhap_Click kiểm tra Program.dtCaThi.Rows.Count); đóng kết nối server cơ sở
                if (dtCaThi.Rows.Count == 0)
                    Program.conn.Close();

                Program.username = maSV;
                Program.mMaSV = maSV;
                Program.mHoten = hoTen;
                Program.mLop = maLop;
                Program.mTenCoSo = tenCoSo;
                Program.mGroup = "SINHVIEN";
                Program.dtCaThi = dtCaThi; // FormThi dùng danh sách này để sinh viên chọn môn thi
                Program.mChinhanh = -1;
                for (int i = 0; i < cmbCoSo.Items.Count; i++)
                {
                    cmbCoSo.SelectedIndex = i;
                    if (string.Equals(cmbCoSo.SelectedValue as string, tenServer, StringComparison.OrdinalIgnoreCase))
                    {
                        Program.mChinhanh = i;
                        break;
                    }
                }
                Program.servername = tenServer; // SelectedIndexChanged có thể đã đổi servername
            }
            catch (SqlException ex)
            {
                HienLoi("Lỗi trong quá trình tra cứu thông tin sinh viên:\n" + ex.Message);
                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnDangNhap.Enabled = true;
            }
            return true;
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
