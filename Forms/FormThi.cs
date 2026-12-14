using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace THITN.Forms
{
    public partial class FormThi : Form
    {
        public FormThi()
        {
            InitializeComponent();
        }

        // Nạp thông tin sinh viên và các ca thi hôm nay (Program.dtCaThi, lấy lúc đăng nhập)
        private void FormThi_Load(object sender, EventArgs e)
        {
            lblThongTinSV.Text = "SV: " + Program.mHoten + " (" + Program.mMaSV + ")"
                               + "   |   Lớp: " + Program.mLop
                               + "   |   " + Program.mTenCoSo;

            DataTable dt = Program.dtCaThi;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Hôm nay không có ca thi nào cho bạn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnBatDauThi.Enabled = false;
                return;
            }

            // Tên hiển thị: "Tên môn - Lần x (Trình độ y, n câu, t phút)"
            if (!dt.Columns.Contains("DISPLAY_TEXT"))
            {
                dt.Columns.Add("DISPLAY_TEXT", typeof(string));
                foreach (DataRow r in dt.Rows)
                {
                    r["DISPLAY_TEXT"] = r["TENMH"].ToString().Trim() + " - Lần " + r["LAN"]
                        + " (Trình độ " + r["TRINHDO"].ToString().Trim() + ", "
                        + r["SOCAUTHI"] + " câu, " + r["THOIGIAN"] + " phút)";
                }
            }

            cmbCaThi.DisplayMember = "DISPLAY_TEXT";
            cmbCaThi.DataSource = dt;
            cmbCaThi.SelectedIndex = 0;
        }

        private DataRow CaThiDangChon()
        {
            DataRowView drv = cmbCaThi.SelectedItem as DataRowView;
            return drv != null ? drv.Row : null;
        }

        private void cmbCaThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRow row = CaThiDangChon();
            lblChiTietCaThi.Text = row == null ? "" :
                "Ngày thi: " + Convert.ToDateTime(row["NGAYTHI"]).ToString("dd/MM/yyyy")
                + "   |   Số câu: " + row["SOCAUTHI"] + "   |   Thời gian: " + row["THOIGIAN"] + " phút";
        }

        private void btnBatDauThi_Click(object sender, EventArgs e)
        {
            DataRow row = CaThiDangChon();
            if (row == null)
            {
                MessageBox.Show("Vui lòng chọn môn thi hợp lệ trong danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string confirm = "Xác nhận bắt đầu thi:\n"
                + "- Sinh viên: " + Program.mHoten + " (" + Program.mMaSV + ")\n"
                + "- Lớp: " + Program.mLop + "\n"
                + "- Môn thi: " + row["TENMH"] + "\n"
                + "- Lần thi: " + row["LAN"] + " | Trình độ: " + row["TRINHDO"] + "\n"
                + "- Số câu: " + row["SOCAUTHI"] + " câu | Thời gian: " + row["THOIGIAN"] + " phút\n\n"
                + "Bạn có chắc chắn muốn bắt đầu làm bài thi ngay không?";
            if (MessageBox.Show(confirm, "Xác nhận vào thi", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Lưu ca thi đã chọn
            Program.mMAMH = row["MAMH"].ToString().Trim();
            Program.mTENMH = row["TENMH"].ToString().Trim();
            Program.mLanThi = Convert.ToInt32(row["LAN"]);
            Program.mTrinhDo = row["TRINHDO"].ToString().Trim();
            Program.mSoCauThi = Convert.ToInt32(row["SOCAUTHI"]);
            Program.mThoiGianThi = Convert.ToInt32(row["THOIGIAN"]);
            Program.mNgayThi = Convert.ToDateTime(row["NGAYTHI"]);

            // Lấy đề thi từ server cơ sở (Program.conn đã kết nối lúc đăng nhập)
            try
            {
                if (Program.conn.State == ConnectionState.Closed) Program.conn.Open();
                DataTable dtDe = new DataTable();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_LayDeThi", Program.conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MAMH", Program.mMAMH);
                    cmd.Parameters.AddWithValue("@TRINHDO", Program.mTrinhDo);
                    cmd.Parameters.AddWithValue("@SOCAUTHI", (short)Program.mSoCauThi);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dtDe);
                }
                Program.dtDeThi = dtDe;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không lấy được đề thi:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbCaThi.Enabled = false;
            btnBatDauThi.Enabled = false;

            // TODO: giao diện làm bài (hiển thị câu hỏi, chọn đáp án, đếm giờ, nộp bài)
            MessageBox.Show("Đã tải " + Program.dtDeThi.Rows.Count + " câu hỏi môn " + Program.mTENMH + ".\n"
                + "(Phần giao diện làm bài sẽ làm ở bước tiếp theo.)", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
