/*
  1) Mở SSMS -> New Query -> chạy file này.
  2) Tạo DB: QLSV_DB
  3) Tạo bảng: TaiKhoan, Lop, SinhVien
  4) Tạo dữ liệu mẫu:
     - user: admin
     - pass: 123456
     (password lưu SHA256 HEX, giống hàm PasswordHasher.Sha256Hex trong project)
*/

IF DB_ID(N'QLSV_DB') IS NULL
BEGIN
    CREATE DATABASE QLSV_DB;
END
GO

USE QLSV_DB;
GO

IF OBJECT_ID(N'dbo.SinhVien', N'U') IS NOT NULL DROP TABLE dbo.SinhVien;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.Lop', N'U') IS NOT NULL DROP TABLE dbo.Lop;
GO

CREATE TABLE dbo.TaiKhoan
(
    Username      nvarchar(50)  NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    PasswordHash  nvarchar(64)  NOT NULL,
    IsActive      bit           NOT NULL CONSTRAINT DF_TaiKhoan_IsActive DEFAULT(1)
);
GO

CREATE TABLE dbo.Lop
(
    MaLop   nvarchar(20)  NOT NULL CONSTRAINT PK_Lop PRIMARY KEY,
    TenLop  nvarchar(100) NOT NULL
);
GO

CREATE TABLE dbo.SinhVien
(
    MaSV      nvarchar(20)  NOT NULL CONSTRAINT PK_SinhVien PRIMARY KEY,
    HoTen     nvarchar(100) NOT NULL,
    NgaySinh  date          NOT NULL,
    GioiTinh  bit           NOT NULL, -- 1=Nam, 0=Nữ
    DiaChi    nvarchar(200) NULL,
    MaLop     nvarchar(20)  NOT NULL,
    CONSTRAINT FK_SinhVien_Lop FOREIGN KEY (MaLop) REFERENCES dbo.Lop(MaLop)
);
GO

CREATE INDEX IX_SinhVien_MaLop ON dbo.SinhVien(MaLop);
GO

-- Data mẫu
INSERT INTO dbo.TaiKhoan(Username, PasswordHash, IsActive)
VALUES
    (N'admin', N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1);
GO

INSERT INTO dbo.Lop(MaLop, TenLop)
VALUES
    (N'CNTT_K46A', N'CNTT K46A'),
    (N'CNTT_K46B', N'CNTT K46B'),
    (N'KT_K47',    N'Kế toán K47');
GO

INSERT INTO dbo.SinhVien(MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop)
VALUES
    (N'SV01', N'Nguyễn Văn A', '2004-01-15', 1, N'Hà Nội',      N'CNTT_K46A'),
    (N'SV02', N'Trần Thị B',   '2004-05-20', 0, N'Đà Nẵng',     N'CNTT_K46B'),
    (N'SV03', N'Lê Văn C',     '2003-12-02', 1, N'Hồ Chí Minh', N'CNTT_K46A');
GO

/*
  Nếu bạn chạy app bằng Windows Authentication (Integrated Security=True)
  mà bị lỗi: "Login failed for user 'MSI\\ngocq'", hãy cấp quyền cho tài khoản Windows của bạn.

  Đổi đúng tên Windows login của bạn (ví dụ MSI\ngocq) rồi chạy đoạn dưới.
*/

USE master;
GO

IF SUSER_ID(N'MSI\ngocq') IS NULL
BEGIN
    CREATE LOGIN [MSI\ngocq] FROM WINDOWS;
END
GO

USE QLSV_DB;
GO

IF USER_ID(N'MSI\ngocq') IS NULL
BEGIN
    CREATE USER [MSI\ngocq] FOR LOGIN [MSI\ngocq];
END
GO

ALTER ROLE db_datareader ADD MEMBER [MSI\ngocq];
ALTER ROLE db_datawriter ADD MEMBER [MSI\ngocq];
GO

