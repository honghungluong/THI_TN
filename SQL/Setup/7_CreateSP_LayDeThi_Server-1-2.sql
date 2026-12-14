-- =============================================================================
-- Chạy trên  : SERVER1 và SERVER2 (từng server một, nơi sinh viên thi và có bảng BODE)
-- Ghi chú    : SP không được replicate nên phải tạo trên từng server
-- Nội dung   : tạo SP sp_LayDeThi
-- =============================================================================
USE [TN_CSDLPT];
GO

IF OBJECT_ID('dbo.sp_LayDeThi', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_LayDeThi;
GO

CREATE PROC dbo.sp_LayDeThi
    @MAMH CHAR(5),
    @TRINHDO CHAR(1),
    @SOCAUTHI SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Kiểm tra số lượng câu hỏi hiện có trong ngân hàng BODE
    DECLARE @SoLuongCo INT;
    SELECT @SoLuongCo = COUNT(*) 
    FROM dbo.BODE 
    WHERE MAMH = @MAMH AND TRINHDO = @TRINHDO;

    IF @SoLuongCo < @SOCAUTHI
    BEGIN
        DECLARE @Msg NVARCHAR(250) = FORMATMESSAGE(N'Không đủ số lượng câu hỏi trong ngân hàng đề! (Hiện có: %d câu / Yêu cầu: %d câu)', @SoLuongCo, @SOCAUTHI);
        RAISERROR(@Msg, 16, 1);
        RETURN;
    END

    -- 2. Lấy ngẫu nhiên @SOCAUTHI câu hỏi từ bảng BODE
    SELECT TOP (@SOCAUTHI)
        CAUHOI,
        MAMH,
        TRINHDO,
        NOIDUNG,
        A,
        B,
        C,
        D,
        DAP_AN
    FROM dbo.BODE
    WHERE MAMH = @MAMH AND TRINHDO = @TRINHDO
    ORDER BY NEWID();
END
GO



