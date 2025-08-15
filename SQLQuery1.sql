CREATE DATABASE Cua_hang_the_thao_tungtit;
GO
USE Cua_hang_the_thao_tungtit;
GO
CREATE TABLE Admin (
    MaAdmin INT PRIMARY KEY,
    TenDangNhap NVARCHAR(100) NOT NULL,
    MatKhau NVARCHAR(MAX) NOT NULL,
    Quyen NVARCHAR(50),
    NgayTao DATETIME
);

CREATE TABLE DanhMucSanPham (
    MaDanhMuc INT PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);

CREATE TABLE PhuongThucThanhToan (
    MaPhuongThuc INT PRIMARY KEY,
    TenPhuongThuc NVARCHAR(100) NOT NULL
);

CREATE TABLE Sizes (
    MaSize INT PRIMARY KEY,
    TenSize NVARCHAR(20) NOT NULL
);

CREATE TABLE NguoiDung (
    MaNguoiDung INT PRIMARY KEY,
    HoTen NVARCHAR(100),
    Email NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NOT NULL,
    MatKhau NVARCHAR(MAX) NOT NULL,
    NgayTao DATETIME,
    GioiTinh NVARCHAR(20),
    NgaySinh DATE
);
CREATE TABLE SanPham (
    MaSanPham INT PRIMARY KEY,
    TenSanPham NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255),
    Gia DECIMAL NOT NULL,
    HinhAnh NVARCHAR(255),
    MaDanhMuc INT,
    MaAdmin INT,
    NgayTao DATETIME,
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMucSanPham(MaDanhMuc),
    FOREIGN KEY (MaAdmin) REFERENCES Admin(MaAdmin)
);

CREATE TABLE DonHang (
    MaDonHang INT PRIMARY KEY,
    MaNguoiDung INT,
    MaPhuongThuc INT,
    MaAdmin INT,
    NgayDat DATETIME,
    TrangThai NVARCHAR(50),
    DaThanhToan BIT,
    TongTien DECIMAL NOT NULL,
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (MaPhuongThuc) REFERENCES PhuongThucThanhToan(MaPhuongThuc),
    FOREIGN KEY (MaAdmin) REFERENCES Admin(MaAdmin)
);

CREATE TABLE GioHang (
    MaGioHang INT PRIMARY KEY,
    MaNguoiDung INT,
    MaSanPham INT,
    MaSize INT,A
    SoLuong INT,
    NgayThem DATETIME,
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaSize) REFERENCES Sizes(MaSize)
);
CREATE TABLE DiaChiGiaoHang (
    MaDiaChi INT PRIMARY KEY,
    MaNguoiDung INT,
    DiaChi NVARCHAR(255),
    PhuongXa NVARCHAR(100),
    QuanHuyen NVARCHAR(100),
    TinhThanh NVARCHAR(100),
    GhiChu NVARCHAR(255),
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);

CREATE TABLE ChiTietDonHang (
    MaChiTiet INT PRIMARY KEY,
    MaDonHang INT,
    MaSanPham INT,
    MaSize INT,
    SoLuong INT,
    DonGia DECIMAL,
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaSize) REFERENCES Sizes(MaSize)
);
CREATE TABLE DanhGiaSanPham (
    MaDanhGia INT PRIMARY KEY,
    MaNguoiDung INT,
    MaSanPham INT,
    NoiDung NVARCHAR(500),
    SoSao INT,
    NgayDanhGia DATETIME,
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

CREATE TABLE LichSuTrangThaiDonHang (
    MaLichSu INT PRIMARY KEY,
    MaDonHang INT,
    TrangThaiCu NVARCHAR(50),
    TrangThaiMoi NVARCHAR(50),
    ThoiGian DATETIME,
    GhiChu NVARCHAR(255),
    MaAdmin INT,
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaAdmin) REFERENCES Admin(MaAdmin)
);

CREATE TABLE NhanVien (
    MaNhanVien INT PRIMARY KEY,
    HoTen NVARCHAR(100),
    Email NVARCHAR(100),
    SoDienThoai NVARCHAR(15),
    MatKhau NVARCHAR(MAX),
    ChucVu NVARCHAR(50),
    NgayTao DATETIME,
    MaAdmin INT,
    FOREIGN KEY (MaAdmin) REFERENCES Admin(MaAdmin)
);

CREATE TABLE SizeSanPham (
    MaSanPham INT NOT NULL,
    MaSize INT NOT NULL,
    SoLuong INT,
    PRIMARY KEY (MaSanPham, MaSize),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaSize) REFERENCES Sizes(MaSize)
);

CREATE TABLE DatLaiMatKhau (
    MaToken INT PRIMARY KEY,
    MaNguoiDung INT,
    MaXacNhan NVARCHAR(255),
    ThoiHan DATETIME,
    DaSuDung BIT,
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);
