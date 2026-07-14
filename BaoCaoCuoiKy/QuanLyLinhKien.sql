-- 1. TẠO DATABASE
CREATE DATABASE QuanLyLinhKien;
GO
USE QuanLyLinhKien;
GO

-- 2. TẠO CÁC BẢNG DANH MỤC (BẢNG CHA)
-- Bảng Loại Linh Kiện
CREATE TABLE LoaiLinhKien (
    MaLoai NVARCHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- Bảng Nhà Cung Cấp
CREATE TABLE NhaCungCap (
    MaNCC NVARCHAR(20) PRIMARY KEY,
    TenNCC NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SoDienThoai NVARCHAR(15)
);

-- Bảng Nhân Viên
CREATE TABLE NhanVien (
    MaNV NVARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100),
    MatKhau NVARCHAR(50),
    Quyen NVARCHAR(20) -- Admin hoặc Nhân viên
);

-- Bảng Khách Hàng
CREATE TABLE KhachHang (
    MaKH NVARCHAR(20) PRIMARY KEY,
    TenKH NVARCHAR(100),
    DienThoai NVARCHAR(15)
);

-- Bảng Khuyến Mãi
CREATE TABLE KhuyenMai (
    MaKM NVARCHAR(20) PRIMARY KEY,
    TenChuongTrinh NVARCHAR(100),
    PhanTramGiam INT,
    NgayBatDau DATE,
    NgayKetThuc DATE
);

-- 3. TẠO CÁC BẢNG NGHIỆP VỤ (BẢNG CON)
-- Bảng Linh Kiện
CREATE TABLE LinhKien (
    MaLK NVARCHAR(20) PRIMARY KEY,
    TenLK NVARCHAR(200) NOT NULL,
    DonGia DECIMAL(18, 2),
    SoLuongKho INT,
    MaLoai NVARCHAR(20),
    FOREIGN KEY (MaLoai) REFERENCES LoaiLinhKien(MaLoai)
);

CREATE TABLE QuanLyPhieuNhap (
    -- Thông tin chung của phiếu nhập
    MaPN NVARCHAR(20),
    NgayNhap DATETIME DEFAULT GETDATE(),
    TenNhanVien NVARCHAR(100), -- Tương ứng với ComboBox "Nhân Viên"
    MaNCC NVARCHAR(20),        -- Tương ứng với ComboBox "Nhà Cung Cấp"

    -- Thông tin chi tiết linh kiện (Phần trong bảng Chi Tiết)
    MaPhieu NVARCHAR(20),   -- Tương ứng với "Mã phiếu"
    TenLinhKien NVARCHAR(100), -- Tương ứng với "Tên linh kiện"
    SoLuong INT,               -- Tương ứng với "Số lượng"
    DonGia DECIMAL(18, 2),     -- Tương ứng với "Đơn giá"
    ThanhTien AS (SoLuong * DonGia), -- Cột tự động tính toán

    -- Tổng tiền của cả phiếu (Cột này sẽ lặp lại cho các dòng cùng MaPN)
    TongTienPhieu DECIMAL(18, 2),

    -- Khóa chính sẽ là sự kết hợp của Mã Phiếu và Mã Linh Kiện
    PRIMARY KEY (MaPN, MaPhieu)
);


CREATE TABLE HoaDonTongHop (
    -- Thông tin chung (Lưu trực tiếp Tên như trên giao diện)
    MaHD NVARCHAR(20) NOT NULL,
    NgayLap DATETIME DEFAULT GETDATE(),
    TenNhanVien NVARCHAR(100), -- Sửa từ MaNV thành TenNhanVien
    TenKhachHang NVARCHAR(100), -- Sửa từ MaKH thành TenKhachHang
    
    -- Thông tin Linh Kiện
    MaLinhKien NVARCHAR(20),
    TenLinhKien NVARCHAR(100),  -- Thêm tên linh kiện để gộp triệt để
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL,
    
    -- Cột tính toán tự động từng dòng
    ThanhTien AS (SoLuong * DonGia),
    
    -- Tổng tiền của cả hóa đơn (Thường dùng để lưu kết quả cuối cùng)
    TongTienHienTai DECIMAL(18, 2) DEFAULT 0
);


-- Bảng Bảo Hành
CREATE TABLE BaoHanh (
    MaBH NVARCHAR(20) PRIMARY KEY,
    MaLK NVARCHAR(20),
    MaKH NVARCHAR(20),
    NgayBatDau DATETIME,
    ThoiHanThang INT,
    GhiChu NVARCHAR(200),
    FOREIGN KEY (MaLK) REFERENCES LinhKien(MaLK),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- 4. THÊM DỮ LIỆU MẪU (ĐỂ TEST GIAO DIỆN)
INSERT INTO LoaiLinhKien (MaLoai, TenLoai) VALUES 
('CPU', N'Bộ vi xử lý'),
('RAM', N'Bộ nhớ trong'),
('VGA', N'Card đồ họa'),
('SSD', N'Ổ cứng SSD'),
('MAIN', N'Bo mạch chủ'),
('PSU', N'Nguồn máy tính'),
('CASE', N'Vỏ máy tính');

-- 3. THÊM NHÂN VIÊN (Sử dụng MaVn theo đúng Model C# của bạn)
INSERT INTO NhanVien (MaNV, HoTen, MatKhau, Quyen) VALUES 
('admin', N'Quản trị viên', '123', 'Admin'),
('nv01', N'Nguyễn Bích Ngọc', '123', 'Staff'),
('nv02', N'Trần Minh Tâm', '123', 'Staff'),
('nv03', N'Lê Hoàng Nam', '123', 'Staff'),
('nv04', N'Phạm Mỹ Linh', '123', 'Staff'),
('nv05', N'Đặng Quốc Bảo', '123', 'Staff');

-- 4. THÊM KHÁCH HÀNG (Dữ liệu nhiều để test cuộn trang)
INSERT INTO KhachHang (MaKH, TenKH, DienThoai) VALUES 
('KH01', N'Nguyễn Văn An', '0901111111'),
('KH02', N'Trần Thị Bình', '0902222222'),
('KH03', N'Lê Quốc Cường', '0903333333'),
('KH04', N'Phạm Thị Dung', '0904444444'),
('KH05', N'Hoàng Văn Em', '0905555555'),
('KH06', N'Nguyễn Minh Triết', '0906666666'),
('KH07', N'Võ Thị Sáu', '0907777777');

-- 5. THÊM LINH KIỆN
INSERT INTO LinhKien (MaLK, TenLK, DonGia, SoLuongKho, MaLoai) VALUES 
('LK01', N'Core i9-14900K', 15000000, 10, 'CPU'),
('LK02', N'Ryzen 9 7950X', 14500000, 8, 'CPU'),
('LK03', N'Corsair Vengeance 32GB', 3500000, 25, 'RAM'),
('LK04', N'Kingston Fury 16GB', 1500000, 50, 'RAM'),
('LK05', N'RTX 4090 Rog Strix', 65000000, 5, 'VGA'),
('LK06', N'RTX 4070 Ti MSI', 22000000, 12, 'VGA'),
('LK07', N'Samsung 990 Pro 1TB', 3200000, 30, 'SSD'),
('LK08', N'ASUS Z790 Maximus', 18000000, 7, 'MAIN');

-- 6. THÊM NHÀ CUNG CẤP
INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SoDienThoai) VALUES 
('NCC01', N'Phong Vũ Computer', N'TP.HCM', '19001835'),
('NCC02', N'GearVN', N'Hà Nội', '18006975'),
('NCC03', N'Nguyễn Công PC', N'Đà Nẵng', '0971113333');

-- 7. THÊM KHUYẾN MÃI & BẢO HÀNH
INSERT INTO KhuyenMai VALUES ('KM_HE', N'Chào Hè 2026', 15, '2026-05-01', '2026-06-01');
INSERT INTO BaoHanh VALUES ('BH01', 'LK01', 'KH01', '2026-04-07', 36, N'Bảo hành chính hãng Intel');