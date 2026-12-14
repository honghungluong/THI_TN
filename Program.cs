using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using THITN.Forms;

namespace THITN
{
    internal static class Program
    {
        // Quản lý kết nối
        public static SqlConnection conn = new SqlConnection();
        public static String connstr;
        public static string databaseName = ConfigurationManager.AppSettings["DatabaseName"] ?? throw new InvalidOperationException("Chưa cấu hình 'DatabaseName' trong App.config.");
        public static String connstr_publisher = "Data Source=" + Environment.MachineName + ";Initial Catalog=" + databaseName + ";Integrated Security=True;TrustServerCertificate=True"; // hoặc dùng tài khoản sa/tài khoản mặc định để đọc View phân mảnh
        // Biến lưu thông tin phiên đăng nhập
        public static String servername = "";
        public static String mlogin = "";
        public static String password = "";
        public static String database = "TN_CSDLPT"; // Tên database trên các phân mảnh
        public static String remotelogin = "HTKN";  // Login hỗ trợ kết nối chéo phân mảnh (nếu có)
        public static String remotepassword = "123";
        public static String username = ""; // Mã nhân viên / mã GV
        public static String mHoten = "";
        public static String mGroup = "";   // Nhóm quyền: CONGTY / CHINHANH / USER (hoặc COSO / PGV / GIANGVIEN)
        public static int mChinhanh = 0;
        public static BindingSource bds_dspm = new BindingSource(); // Lưu danh sách phân mảnh

        // Đăng nhập Sinh viên: dùng login chung SINHVIEN trên SERVER0 (publisher) để tra cứu,
        // sau đó kết nối sang server cơ sở của sinh viên bằng chính login này
        public static String sinhvienServerName = Environment.MachineName;
        public static String sinhvienLogin = "SINHVIEN";
        public static String sinhvienPassword = "sinhvien";

        // Thông tin sinh viên đang thi
        public static String mMaSV = "";
        public static String mLop = "";
        public static String mTenCoSo = "";
        public static DataTable dtCaThi = null; // Các ca thi hôm nay của lớp mà SV chưa thi

        // Ca thi sinh viên đã chọn trong FormThi
        public static String mMAMH = "";
        public static String mTENMH = "";
        public static int mLanThi = 1;
        public static String mTrinhDo = "";
        public static int mSoCauThi = 0;
        public static int mThoiGianThi = 0;
        public static DateTime mNgayThi = DateTime.Now;
        public static DataTable dtDeThi = null; // Đề thi lấy từ sp_LayDeThi
        // Hàm mở kết nối
        public static int KetNoi()
        {
            if (Program.conn != null && Program.conn.State == ConnectionState.Open)
                Program.conn.Close();
            try
            {
                Program.connstr = "Data Source=" + Program.servername +
                                  ";Initial Catalog=" + Program.database +
                                  ";User ID=" + Program.mlogin +
                                  ";Password=" + Program.password;
                Program.conn.ConnectionString = Program.connstr;
                Program.conn.Open();
                return 1; // Kết nối thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu.\nBạn xem lại user name và password.\n" + ex.Message, "", MessageBoxButtons.OK);
                return 0; // Kết nối thất bại
            }
        }
        // Hàm thực thi truy vấn trả về SqlDataReader
        public static SqlDataReader ExecSqlDataReader(String strLenh)
        {
            SqlDataReader myreader;
            SqlCommand sqlcmd = new SqlCommand(strLenh, Program.conn);
            sqlcmd.CommandType = CommandType.Text;
            if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
            try
            {
                myreader = sqlcmd.ExecuteReader();
                return myreader;
            }
            catch (SqlException ex)
            {
                Program.conn.Close();
                MessageBox.Show(ex.Message);
                return null;
            }
        }
        // Hàm nạp dữ liệu vào DataTable
        public static DataTable ExecSqlDataTable(String cmd)
        {
            DataTable dt = new DataTable();
            if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd, conn);
            da.Fill(dt);
            conn.Close();
            return dt;
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Khởi tạo FormMain sẵn trong bộ nhớ
            //formChinh = new FormMain();
            Application.Run(new FormDangNhap());
        }
    }
}
