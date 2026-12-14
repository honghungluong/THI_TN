đề **Thi trắc nghiệm** của môn CSDL phân tán: WinForms C# (.NET 4.8) + SQL Server, chia 2 cơ sở (`COSO_1`, `COSO_2`), có 5 nhóm quyền `TRUONG / COSO_1 / COSO_2 / GIAOVIEN / SINHVIEN` và báo cáo bằng Crystal Report. Dưới đây là các đầu việc theo thứ tự nên làm.

---

## 1. Phân tích và thiết kế CSDL
- [ ] Đọc kỹ đề, liệt kê chức năng theo từng nhóm quyền.
- [ ] Thiết kế các bảng `COSO, KHOA, LOP, SINHVIEN, GIAOVIEN, MONHOC, BODE, GIAOVIEN_DANGKY, BANGDIEM` (xem [DS.xsd](file:///c:/Users/Asus/Downloads/PTIT/CSDLPT/THI-TRAC-NGHIEM/THI%20TRAC%20NGHIEM/THI%20TRAC%20NGHIEM/DS.xsd)), gồm khóa chính, khóa ngoại và ràng buộc check/unique.
- [ ] **Thiết kế phân mảnh** (đây là phần thầy chấm nặng nhất):
  - Phân mảnh ngang chính: `KHOA` theo `MACS`.
  - Phân mảnh ngang dẫn xuất: `LOP → SINHVIEN → BANGDIEM`, `GIAOVIEN → BODE`, `GIAOVIEN_DANGKY`.
  - Nhân bản toàn bộ: `MONHOC`, `COSO`.
  - Tạo một site tra cứu, chứa thông tin cần kiểm tra trùng trên toàn hệ thống (ví dụ bảng `SINHVIEN`, `GIAOVIEN`).
- [ ] Vẽ sơ đồ phân mảnh và chứng minh tính đầy đủ, tái thiết được, rời nhau.

## 2. Dựng hệ thống phân tán trên SQL Server
- [ ] Cài 3–4 instance: server gốc (publisher), `CS1`, `CS2`, và site tra cứu nếu có.
- [ ] Cấu hình Distributor, tạo **Merge Publication** có filter theo cơ sở, rồi tạo Subscription cho từng site.
- [ ] Tạo **Linked Server** giữa các site (login `HOTROKETNOI` như trong [Program.cs](file:///c:/Users/Asus/Downloads/PTIT/CSDLPT/THI-TRAC-NGHIEM/THI%20TRAC%20NGHIEM/THI%20TRAC%20NGHIEM/Program.cs#L20-L39)).
- [ ] Test đồng bộ: sửa dữ liệu ở một site rồi kiểm tra site kia có cập nhật không.

> ⚠️ Trong repo này `servername1 = servername2 = servername_root` (cùng một máy), tức là khi demo họ không chạy phân tán thật. Bài của bạn nên trỏ tới các instance khác nhau.

## 3. Phân quyền và bảo mật
- [ ] Tạo các role `TRUONG, COSO_1, COSO_2, GIAOVIEN, SINHVIEN` trên mỗi site và cấp quyền theo đề.
- [ ] SP `sp_dangnhap`: trả về username, tên nhóm và họ tên từ login.
- [ ] SP `SP_THUCHIENTAOLOGIN`: tạo login, user và gán role (trả về 0/1/2 khi thành công / trùng login / trùng user).
- [ ] Cho sinh viên đăng nhập (thường dùng chung một login, sau đó kiểm tra mã SV và mật khẩu trong bảng).

## 4. Viết stored procedure (phần lõi nghiệp vụ)
| Nhóm | Các SP (tên lấy theo repo) |
|---|---|
| Kiểm tra trùng mã (gọi qua Linked Server sang site khác) | `sp_kiemtraMaKhoa, sp_kiemtraMaLop, sp_kiemtraMaSinhVien, sp_kiemtraMaGiaoVien, sp_kiemtraMaMonHoc` |
| Đăng ký thi | `sp_DemSoBoDeTheoMonHocVaTrinhDo, sp_KiemTraSoLanThiCuaMonHoc` |
| Thi | `SP_KIEMTRADIEUKIENTHI, SP_KIEMTRAMONHOC_THI, SP_LaySoCauHoiTraVe, SP_LAYCAUHOITHI` (lấy câu hỏi ngẫu nhiên theo trình độ A/B/C), `SP_NHAP_DIEM` |
| Thông tin | `SP_THONGTINSINHVIEN, sp_layDanhSachKhoa` |
| Báo cáo | `SP_DSSV_LOP`, bảng điểm môn học theo lớp, danh sách đăng ký thi, kết quả thi của sinh viên (xem lại bài làm) |

## 5. Ứng dụng WinForms
- [ ] Màn hình đăng nhập: chọn cơ sở, đổi `servername` cho phù hợp, rồi bật/tắt menu theo nhóm quyền.
- [ ] Các form CRUD (Thêm, Sửa, Xóa, Ghi, Phục hồi/Undo, Làm mới): Khoa, Lớp, Sinh viên, Giáo viên, Môn học, Bộ đề (câu hỏi).
  - Nhóm `TRUONG` được chọn cơ sở để **xem** dữ liệu nhưng không được sửa.
  - Nhóm `COSO` chỉ thao tác trên cơ sở của mình.
- [ ] Form giáo viên đăng ký thi (lớp, môn, trình độ, ngày, lần thi, số câu, thời gian).
- [ ] Form thi: đồng hồ đếm ngược, hiển thị câu hỏi và đáp án, chấm điểm, lưu bài làm. Giáo viên được thi thử nhưng không ghi điểm.
- [ ] Form tạo tài khoản.
- [ ] Báo cáo: dùng Crystal Report như repo, hoặc DevExpress XtraReport/RDLC (dễ cài hơn).

## 6. Dữ liệu mẫu và kiểm thử
- [ ] Nhập dữ liệu mẫu cho cả 2 cơ sở: khoa, lớp, sinh viên, giáo viên, khoảng 50+ câu hỏi mỗi môn và trình độ.
- [ ] Test theo từng role: đăng nhập, phân quyền, trùng mã giữa các site, đồng bộ replication, thi và chấm điểm, báo cáo.

## 7. Báo cáo và demo
- [ ] Viết báo cáo Word: đặt vấn đề, sơ đồ ERD, thiết kế phân mảnh, cấu hình replication (có ảnh chụp), danh sách SP, phân quyền, giao diện.
- [ ] Chuẩn bị kịch bản demo, ví dụ thêm sinh viên ở CS1 rồi đăng nhập CS2 kiểm tra trùng mã.

---

### Điểm yếu của repo này nên làm tốt hơn
- Câu lệnh SQL được **ghép chuỗi trực tiếp**, dễ bị SQL injection. Nên dùng `SqlCommand` với `Parameters`.
- Tên server bị hardcode, nên chuyển vào `app.config`.
- Không có script `.sql` tạo CSDL, SP và replication (chỉ có file `.mdf`/`.rar`). Bạn nên lưu riêng các script này để nộp kèm và tiện dựng lại.
- Báo cáo mới có danh sách sinh viên theo lớp, cần bổ sung các báo cáo còn lại theo đề.

Nếu bạn gửi đề chính thức của thầy, mình có thể đối chiếu xem repo này còn thiếu chức năng nào, hoặc viết sẵn script phân mảnh, replication và các SP.
