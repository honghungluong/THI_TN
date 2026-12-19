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

### Thứ tự chạy script SQL
Tên file có dạng `<bước>_<HànhĐộng>_Server-<n[-n...]>.sql`; phần `Server-...` cho biết file chạy trên server nào. Chạy lần lượt theo số bước, các file cùng số bước chạy theo thứ tự trong bảng.

| Bước | File (`SQL/Setup`) | Chạy trên |
|---|---|---|
| 0 | `0_CreateDatabase_Server-0-1-2-3.sql` | Server 0, 1, 2, 3 |
| 1 | `1_Initialize_Structure_and_Data_Server-0.sql` | Server 0 |
| 2 | `2_ConfigureDistribution_Server-0.sql` | Server 0 |
| 3 | `3_CreatePublication_CoSo1_Server-0.sql`, `3_CreatePublication_CoSo2_Server-0.sql`, `3_CreatePublication_TraCuu_Server-0.sql` | Server 0 |
| 3 | `3_CreateSubscription_CoSo1_Server-0.sql`, `3_CreateSubscription_CoSo2_Server-0.sql`, `3_CreateSubscription_TraCuu_Server-0.sql` | Server 0 (push tới Server 1, 2, 3) |
| 4 | `4_StartSnapshot_Server-0.sql` (chờ đồng bộ xong rồi mới qua bước sau) | Server 0 |
| 5 | `5_CreateViews_Server-0.sql` | Server 0 |
| 6 | `6_CreateSP_SinhVienThi_Server-0.sql` | Server 0 |
| 7 | `7_CreateSP_LayDeThi_Server-1-2.sql` | Server 1, 2 |
| 8 | `8_PhanQuyen_Server-0.sql`, `8_PhanQuyen_Server-1.sql`, `8_PhanQuyen_Server-2.sql`, `8_PhanQuyen_Server-3.sql` | mỗi file chạy trên đúng server ghi trong tên |
| 9 | `9_CreateSP_DangNhap_Server-1-2.sql` | Server 1, 2 |
| 10 | `10_CreateLogin_GiangVien_Server-1-2.sql` (dùng tài khoản `sa`) | Server 1, 2 |
| 11 | `11_CreateSP_KiemTraMaTonTai_Server-0.sql` (kiểm tra trùng mã khoa / lớp / SV / môn học / giảng viên giữa các cơ sở, môn học / giảng viên đã được dùng chưa; dùng cho form Khoa, Lớp, Nhập sinh viên, Môn học, Giảng viên) | Server 0 |

Gỡ bỏ thì chạy các file trong `SQL/Revert` theo thứ tự số bước từ `0_` đến `4_`.

## 3. Phân quyền và bảo mật
### Quy ước tài khoản
| Đối tượng | Mã đăng nhập | MAKH (bảng GIAOVIEN) | Role | Có login ở |
|---|---|---|---|---|
| Trường | `TR001` | NULL | TRUONG | Server 1 và Server 2 |
| Nhân viên cơ sở | `CS<n><xx>`: `CS101` = Cơ sở 1, nhân viên 01; `CS201` = Cơ sở 2, nhân viên 01 | NULL (không phải giảng viên) | COSO | chỉ server của cơ sở n |
| Giảng viên | MAGV (vd `TH001`, `VT001`) | khoa của giảng viên | GIANGVIEN | server của cơ sở chứa khoa đó |
| Sinh viên | dùng chung login `SINHVIEN` / `sinhvien`, nhập Mã SV khi đăng nhập | - | SINHVIEN | Server 0, 1, 2 |

- Nhân viên cơ sở và Trường được lưu trong bảng `GIAOVIEN` (MAKH = NULL) để `SP_DANGNHAP` lấy được họ tên.
- Dữ liệu mẫu: `CS101`, `CS201` trong `1_Initialize_Structure_and_Data_Server-0.sql`.
- Login được tạo bởi `10_CreateLogin_GiangVien_Server-1-2.sql`, mật khẩu mặc định `123`. Chạy lại script này sẽ sửa role theo đúng quy ước.

### Quyền theo nhóm trên các danh mục
| Nhóm | Khoa | Lớp | Môn học | Sinh viên | Giảng viên |
|---|---|---|---|---|---|
| TRUONG | Thêm / sửa / xóa (tất cả cơ sở, không cần chọn) | Chỉ xem (chọn cơ sở trên thanh Cơ sở) | Chỉ xem (chọn cơ sở) | Chỉ xem (chọn cơ sở) | Chỉ xem (chọn cơ sở) |
| COSO | Thêm / sửa / xóa (cơ sở mình) | Thêm / sửa / xóa (cơ sở mình) | Thêm / sửa / xóa | Thêm / sửa / xóa (cơ sở mình) | Thêm / sửa / xóa (khoa thuộc cơ sở mình) |
| GIANGVIEN | Không thấy menu Danh mục | Không thấy | Không thấy | Không thấy | Không thấy |

- Quyền DB của TRUONG: `GRANT` trên KHOA; `REVOKE` trên LOP, MONHOC, SINHVIEN, GIAOVIEN (mục 1.5 - 1.6 trong `8_PhanQuyen_Server-1/-2.sql`). COSO là db_owner, có thêm `GRANT SELECT, INSERT, UPDATE, DELETE ON GIAOVIEN` (mục 2.2) cho rõ ràng.
- Giảng viên: bảng `GIAOVIEN` nhân bản đủ về mọi site, nên FormGiangVien chỉ hiện giảng viên có MAKH thuộc khoa của cơ sở đang kết nối (TR001, CSnxx có MAKH = NULL không hiện). Kiểm tra trùng MAGV và "giảng viên đã soạn đề / đăng ký thi" qua `sp_KiemTraMaTonTai` (`MAGV`, `MAGV_DUNG`) trên Server 0. Không xóa được giảng viên còn tài khoản đăng nhập.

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

**Repo còn thiếu hoặc lệch so với đề:**
- **Không có phân tán thật.** Cả 3 tên server trong code đều trỏ về cùng một máy, và không có server 3 để tra cứu lớp, sinh viên của cả 2 cơ sở.
- **Thiếu 3 báo cáo đề yêu cầu:** mục 9 (xem lại bài đã thi), mục 10 (bảng điểm có điểm chữ) và mục 11 (danh sách đăng ký thi của 2 cơ sở). Báo cáo danh sách sinh viên theo lớp mà repo có thì đề lại không yêu cầu.
- **Nhóm quyền lệch đề.** Repo dùng `COSO_1`/`COSO_2`, còn đề chỉ có 4 nhóm `Truong, Coso, Giangvien, Sinhvien`.
- **Phần khó nhất phải tự viết lại:** SP lấy đề ngẫu nhiên. SP này phải đúng luật tối thiểu 70% câu đúng trình độ, tối đa 30% câu thấp hơn 1 bậc, ưu tiên câu hỏi ở cơ sở của lớp, thiếu thì lấy thêm ở cơ sở kia qua Linked Server. Logic này nằm trong file `.mdf` nên mình chưa kiểm tra được.

**Bạn cần tự chọn 2 điểm sau và giải thích trong báo cáo:**
1. **Mật khẩu sinh viên.** Đề nói mã SV là login nhưng bảng `SINHVIEN` không có cột mật khẩu. Có 2 cách: thêm cột `PASSWORD` rồi cho sinh viên dùng chung một SQL login, hoặc tạo SQL login riêng cho từng sinh viên.
2. **Lưu bài làm.** Mục 9 cần in lại từng câu và đáp án đã chọn, nhưng `BANGDIEM` chỉ lưu điểm. Phải thêm bảng phụ, ví dụ `CT_BAITHI`.

Mình đọc được code trong lượt trước, nhưng lượt này thư mục workspace không mở được nữa. Có thể bạn đã đổi tên hoặc chuyển nó đi. Nếu muốn mình viết luôn script SQL (tạo DB, SP, role) hoặc code C#, bạn mở lại đúng thư mục dự án nhé.
