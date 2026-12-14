-- =============================================================================
-- SP_DANGNHAP: Lấy thông tin phiên đăng nhập của Giảng viên
-- Chạy trên  : SERVER1 và SERVER2 (từng server một)
-- Chạy sau   : 8_PhanQuyen_Server-1.sql / 8_PhanQuyen_Server-2.sql (cần có sẵn các Role)
--
-- Luồng A    : GV chọn Cơ sở -> App kết nối thẳng SERVERx bằng Login/Password
--              của GV (SQL Server xác thực) -> App gọi EXEC dbo.SP_DANGNHAP
--
-- Lý do không đặt ở Server0:
--   Login / User / Role của GV được tạo trên SERVER1, SERVER2 và KHÔNG được
--   replicate. Server0 không có role TRUONG/COSO/GIANGVIEN.
--
-- Lý do SP không nhận tham số @TENLOGIN:
--   SP đọc chính danh tính đang kết nối (USER_NAME, IS_ROLEMEMBER), nên:
--   + Không cần quyền xem metadata của user khác (role GIANGVIEN không có quyền này).
--   + Người dùng không thể dò quyền / họ tên của login khác.
--
-- Kết quả trả về (luôn đúng 1 dòng):
--   TENLOGIN : Login SQL đang kết nối
--   USERNAME : Database User (quy ước = MAGV)
--   HOTEN    : Họ tên GV (NULL nếu USERNAME không có trong bảng GIAOVIEN)
--   TENNHOM  : TRUONG | COSO | GIANGVIEN (NULL nếu không thuộc nhóm nào)
--   App từ chối đăng nhập khi TENNHOM IS NULL hoặc HOTEN IS NULL.
-- =============================================================================
USE [TN_CSDLPT];
GO

IF OBJECT_ID(N'dbo.SP_DANGNHAP', N'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_DANGNHAP;
GO

CREATE PROCEDURE dbo.SP_DANGNHAP
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TENUSER SYSNAME = USER_NAME();

    -- Ưu tiên nhóm quyền cao nhất nếu user thuộc nhiều role
    DECLARE @TENNHOM SYSNAME =
        CASE
            WHEN IS_ROLEMEMBER(N'TRUONG')    = 1 THEN N'TRUONG'
            WHEN IS_ROLEMEMBER(N'COSO')      = 1 THEN N'COSO'
            WHEN IS_ROLEMEMBER(N'GIANGVIEN') = 1 THEN N'GIANGVIEN'
            ELSE NULL
        END;

    SELECT
        TENLOGIN = SUSER_SNAME(),
        USERNAME = @TENUSER,
        HOTEN    = (SELECT LTRIM(RTRIM(GV.HO)) + N' ' + LTRIM(RTRIM(GV.TEN))
                    FROM dbo.GIAOVIEN AS GV
                    WHERE GV.MAGV = @TENUSER),
        TENNHOM  = @TENNHOM;
END
GO

-- -----------------------------------------------------------------------------
-- Cấp quyền EXECUTE cho các nhóm Giảng viên
-- (COSO là db_owner nên đã có sẵn quyền, GRANT thêm cho rõ ràng)
-- Không cấp cho SINHVIEN.
-- -----------------------------------------------------------------------------
IF DATABASE_PRINCIPAL_ID(N'TRUONG') IS NOT NULL
BEGIN
    GRANT EXECUTE ON dbo.SP_DANGNHAP TO [TRUONG];
    PRINT N'Đã cấp EXECUTE SP_DANGNHAP cho Role TRUONG.';
END
ELSE
    PRINT N'CẢNH BÁO: Chưa có Role TRUONG - hãy chạy 8_PhanQuyen_Server-X.sql trước.';

IF DATABASE_PRINCIPAL_ID(N'COSO') IS NOT NULL
BEGIN
    GRANT EXECUTE ON dbo.SP_DANGNHAP TO [COSO];
    PRINT N'Đã cấp EXECUTE SP_DANGNHAP cho Role COSO.';
END
ELSE
    PRINT N'CẢNH BÁO: Chưa có Role COSO - hãy chạy 8_PhanQuyen_Server-X.sql trước.';

IF DATABASE_PRINCIPAL_ID(N'GIANGVIEN') IS NOT NULL
BEGIN
    GRANT EXECUTE ON dbo.SP_DANGNHAP TO [GIANGVIEN];
    PRINT N'Đã cấp EXECUTE SP_DANGNHAP cho Role GIANGVIEN.';
END
ELSE
    PRINT N'CẢNH BÁO: Chưa có Role GIANGVIEN - hãy chạy 8_PhanQuyen_Server-X.sql trước.';
GO

-- =============================================================================
-- KIỂM THỬ (bỏ comment để chạy, cần quyền sysadmin)
-- Lưu ý: KHÔNG test bằng sa/Windows admin vì sysadmin được map vào dbo.
-- =============================================================================
/*
-- 1. Tạo login + user test (USER name = MAGV) và gán role GIANGVIEN
USE [master];
CREATE LOGIN [TH001] WITH PASSWORD = N'123', DEFAULT_DATABASE = [TN_CSDLPT],
    CHECK_EXPIRATION = OFF, CHECK_POLICY = OFF;
USE [TN_CSDLPT];
CREATE USER [TH001] FOR LOGIN [TH001];
ALTER ROLE [GIANGVIEN] ADD MEMBER [TH001];

-- 2. Giả lập GV đăng nhập rồi gọi SP
EXECUTE AS LOGIN = N'TH001';
    EXEC dbo.SP_DANGNHAP;   -- Kỳ vọng: TH001 | TH001 | KIEU DAC THIEN | GIANGVIEN
REVERT;

-- 3. User không thuộc role GV (vd. sv của SINHVIEN) -> bị từ chối EXECUTE
EXECUTE AS LOGIN = N'SINHVIEN';
    EXEC dbo.SP_DANGNHAP;   -- Kỳ vọng: lỗi "The EXECUTE permission was denied..."
REVERT;

-- 4. Dọn dẹp
-- ALTER ROLE [GIANGVIEN] DROP MEMBER [TH001];
-- DROP USER [TH001];
-- USE [master]; DROP LOGIN [TH001];
*/
