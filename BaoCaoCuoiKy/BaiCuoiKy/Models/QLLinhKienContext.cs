using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BaiCuoiKy.Models;

public partial class QLLinhKienContext : DbContext
{
    public QLLinhKienContext()
    {
    }

    public QLLinhKienContext(DbContextOptions<QLLinhKienContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BaoHanh> BaoHanhs { get; set; }

    public virtual DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<LinhKien> LinhKiens { get; set; }

    public virtual DbSet<LoaiLinhKien> LoaiLinhKiens { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhieuNhap> PhieuNhaps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-QDM2UE1\\SQLEXPRESS;Database=QuanLyLinhKien;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaoHanh>(entity =>
        {
            entity.HasKey(e => e.MaBh).HasName("PK__BaoHanh__272475A324F96081");

            entity.ToTable("BaoHanh");

            entity.Property(e => e.MaBh)
                .HasMaxLength(20)
                .HasColumnName("MaBH");
            entity.Property(e => e.GhiChu).HasMaxLength(200);
            entity.Property(e => e.MaKh)
                .HasMaxLength(20)
                .HasColumnName("MaKH");
            entity.Property(e => e.MaLk)
                .HasMaxLength(20)
                .HasColumnName("MaLK");
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.BaoHanhs)
                .HasForeignKey(d => d.MaKh)
                .HasConstraintName("FK__BaoHanh__MaKH__6477ECF3");

            entity.HasOne(d => d.MaLkNavigation).WithMany(p => p.BaoHanhs)
                .HasForeignKey(d => d.MaLk)
                .HasConstraintName("FK__BaoHanh__MaLK__6383C8BA");
        });

        modelBuilder.Entity<ChiTietHoaDon>(entity =>
        {
            entity.HasKey(e => new { e.MaHd, e.MaLk }).HasName("PK__ChiTietH__9557FA97DD2550AF");

            entity.ToTable("ChiTietHoaDon");

            entity.Property(e => e.MaHd)
                .HasMaxLength(20)
                .HasColumnName("MaHD");
            entity.Property(e => e.MaLk)
                .HasMaxLength(20)
                .HasColumnName("MaLK");
            entity.Property(e => e.DonGiaBan).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaHdNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.MaHd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHoa__MaHD__5FB337D6");

            entity.HasOne(d => d.MaLkNavigation).WithMany(p => p.ChiTietHoaDons)
                .HasForeignKey(d => d.MaLk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHoa__MaLK__60A75C0F");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.MaHd).HasName("PK__HoaDon__2725A6E0A6C82691");

            entity.ToTable("HoaDon");

            entity.Property(e => e.MaHd)
                .HasMaxLength(20)
                .HasColumnName("MaHD");
            entity.Property(e => e.MaKh)
                .HasMaxLength(20)
                .HasColumnName("MaKH");
            entity.Property(e => e.MaNv)
                .HasMaxLength(20)
                .HasColumnName("MaNV");
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaKh)
                .HasConstraintName("FK__HoaDon__MaKH__5CD6CB2B");

            entity.HasOne(d => d.MaNvNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.MaNv)
                .HasConstraintName("FK__HoaDon__MaNV__5BE2A6F2");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKh).HasName("PK__KhachHan__2725CF1E99ABA791");

            entity.ToTable("KhachHang");

            entity.Property(e => e.MaKh)
                .HasMaxLength(20)
                .HasColumnName("MaKH");
            entity.Property(e => e.DienThoai).HasMaxLength(15);
            entity.Property(e => e.TenKh)
                .HasMaxLength(100)
                .HasColumnName("TenKH");
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.MaKm).HasName("PK__KhuyenMa__2725CF15C5787E5C");

            entity.ToTable("KhuyenMai");

            entity.Property(e => e.MaKm)
                .HasMaxLength(20)
                .HasColumnName("MaKM");
            entity.Property(e => e.TenChuongTrinh).HasMaxLength(100);
        });

        modelBuilder.Entity<LinhKien>(entity =>
        {
            entity.HasKey(e => e.MaLk).HasName("PK__LinhKien__2725C77A6231EB9A");

            entity.ToTable("LinhKien");

            entity.Property(e => e.MaLk)
                .HasMaxLength(20)
                .HasColumnName("MaLK");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaLoai).HasMaxLength(20);
            entity.Property(e => e.TenLk)
                .HasMaxLength(200)
                .HasColumnName("TenLK");

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.LinhKiens)
                .HasForeignKey(d => d.MaLoai)
                .HasConstraintName("FK__LinhKien__MaLoai__5441852A");
        });

        modelBuilder.Entity<LoaiLinhKien>(entity =>
        {
            entity.HasKey(e => e.MaLoai).HasName("PK__LoaiLinh__730A57594CBA421F");

            entity.ToTable("LoaiLinhKien");

            entity.Property(e => e.MaLoai).HasMaxLength(20);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.MaNcc).HasName("PK__NhaCungC__3A185DEBECCD3767");

            entity.ToTable("NhaCungCap");

            entity.Property(e => e.MaNcc)
                .HasMaxLength(20)
                .HasColumnName("MaNCC");
            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.SoDienThoai).HasMaxLength(15);
            entity.Property(e => e.TenNcc)
                .HasMaxLength(100)
                .HasColumnName("TenNCC");
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70A748C8F6F");

            entity.ToTable("NhanVien");

            entity.Property(e => e.MaNv)
                .HasMaxLength(20)
                .HasColumnName("MaNV");
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhau).HasMaxLength(50);
            entity.Property(e => e.Quyen).HasMaxLength(20);
        });

        modelBuilder.Entity<PhieuNhap>(entity =>
        {
            entity.HasKey(e => e.MaPn).HasName("PK__PhieuNha__2725E7F081175F2A");

            entity.ToTable("PhieuNhap");

            entity.Property(e => e.MaPn)
                .HasMaxLength(20)
                .HasColumnName("MaPN");
            entity.Property(e => e.MaNcc)
                .HasMaxLength(20)
                .HasColumnName("MaNCC");
            entity.Property(e => e.NgayNhap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTienNhap).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaNccNavigation).WithMany(p => p.PhieuNhaps)
                .HasForeignKey(d => d.MaNcc)
                .HasConstraintName("FK__PhieuNhap__MaNCC__5812160E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
