using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WEB_DO_THE_THAO.Models;

public partial class Cua_hang_the_thao_tungtitContext : DbContext
{
    public Cua_hang_the_thao_tungtitContext()
    {
    }

    public Cua_hang_the_thao_tungtitContext(DbContextOptions<Cua_hang_the_thao_tungtitContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; }

    public virtual DbSet<DanhMucSanPham> DanhMucSanPhams { get; set; }

    public virtual DbSet<DatLaiMatKhau> DatLaiMatKhaus { get; set; }

    public virtual DbSet<DiaChiGiaoHang> DiaChiGiaoHangs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<LichSuTrangThaiDonHang> LichSuTrangThaiDonHangs { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<PhuongThucThanhToan> PhuongThucThanhToans { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<SizeSanPham> SizeSanPhams { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=MSI\\SQLEXPRESS;Database=Cua_hang_the_thao_tungtit;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.MaAdmin).HasName("PK__Admin__49341E38AE518F30");

            entity.ToTable("Admin");

            entity.HasIndex(e => e.TenDangNhap, "UQ__Admin__55F68FC0F3F9C086").IsUnique();

            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Quyen)
                .HasMaxLength(50)
                .HasDefaultValue("Quản trị viên");
            entity.Property(e => e.TenDangNhap).HasMaxLength(100);
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.MaChiTiet).HasName("PK__ChiTietD__CDF0A11427F630EE");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.DonGia).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__ChiTietDo__MaDon__6FE99F9F");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__ChiTietDo__MaSan__70DDC3D8");

            entity.HasOne(d => d.MaSizeNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSize)
                .HasConstraintName("FK__ChiTietDo__MaSiz__71D1E811");
        });

        modelBuilder.Entity<DanhGiaSanPham>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia).HasName("PK__DanhGiaS__AA9515BF2AB7DCFF");

            entity.ToTable("DanhGiaSanPham");

            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(500);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DanhGiaSa__MaNgu__797309D9");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__DanhGiaSa__MaSan__7A672E12");
        });

        modelBuilder.Entity<DanhMucSanPham>(entity =>
        {
            entity.HasKey(e => e.MaDanhMuc).HasName("PK__DanhMucS__B375088709754AFB");

            entity.ToTable("DanhMucSanPham");

            entity.Property(e => e.MoTa).HasMaxLength(255);
            entity.Property(e => e.TenDanhMuc).HasMaxLength(100);
        });

        modelBuilder.Entity<DatLaiMatKhau>(entity =>
        {
            entity.HasKey(e => e.MaToken).HasName("PK__DatLaiMa__C30F950E51DCB8AD");

            entity.ToTable("DatLaiMatKhau");

            entity.Property(e => e.DaSuDung).HasDefaultValue(false);
            entity.Property(e => e.MaXacNhan).HasMaxLength(255);
            entity.Property(e => e.ThoiHan).HasColumnType("datetime");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DatLaiMatKhaus)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DatLaiMat__MaNgu__7E37BEF6");
        });

        modelBuilder.Entity<DiaChiGiaoHang>(entity =>
        {
            entity.HasKey(e => e.MaDiaChi).HasName("PK__DiaChiGi__EB61213E12612471");

            entity.ToTable("DiaChiGiaoHang");

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.PhuongXa).HasMaxLength(100);
            entity.Property(e => e.QuanHuyen).HasMaxLength(100);
            entity.Property(e => e.TinhThanh).HasMaxLength(100);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DiaChiGiaoHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DiaChiGia__MaNgu__74AE54BC");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DonHang__129584AD1B27495D");

            entity.ToTable("DonHang");

            entity.Property(e => e.DaThanhToan).HasDefaultValue(false);
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTien).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Đang xử lý");

            entity.HasOne(d => d.MaAdminNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaAdmin)
                .HasConstraintName("FK__DonHang__MaAdmin__6D0D32F4");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DonHang__MaNguoi__6B24EA82");

            entity.HasOne(d => d.MaPhuongThucNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaPhuongThuc)
                .HasConstraintName("FK__DonHang__MaPhuon__6C190EBB");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.MaGioHang).HasName("PK__GioHang__F5001DA3AEBEB186");

            entity.ToTable("GioHang");

            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__GioHang__MaNguoi__619B8048");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__GioHang__MaSanPh__628FA481");

            entity.HasOne(d => d.MaSizeNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaSize)
                .HasConstraintName("FK__GioHang__MaSize__6383C8BA");
        });

        modelBuilder.Entity<LichSuTrangThaiDonHang>(entity =>
        {
            entity.HasKey(e => e.MaLichSu).HasName("PK__LichSuTr__C443222A38E18A18");

            entity.ToTable("LichSuTrangThaiDonHang");

            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThaiCu).HasMaxLength(50);
            entity.Property(e => e.TrangThaiMoi).HasMaxLength(50);

            entity.HasOne(d => d.MaAdminNavigation).WithMany(p => p.LichSuTrangThaiDonHangs)
                .HasForeignKey(d => d.MaAdmin)
                .HasConstraintName("FK__LichSuTra__MaAdm__02FC7413");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.LichSuTrangThaiDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__LichSuTra__MaDon__02084FDA");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__NguoiDun__C539D76220943002");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.SoDienThoai, "UQ__NguoiDun__0389B7BDA776DFD8").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__NguoiDun__A9D1053456B02827").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(15);
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.MaNhanVien).HasName("PK__NhanVien__77B2CA47352C356D");

            entity.ToTable("NhanVien");

            entity.HasIndex(e => e.Email, "UQ__NhanVien__A9D105342E439441").IsUnique();

            entity.Property(e => e.ChucVu).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(15);

            entity.HasOne(d => d.MaAdminNavigation).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.MaAdmin)
                .HasConstraintName("FK__NhanVien__MaAdmi__07C12930");
        });

        modelBuilder.Entity<PhuongThucThanhToan>(entity =>
        {
            entity.HasKey(e => e.MaPhuongThuc).HasName("PK__PhuongTh__35F7404E9D3CFB4C");

            entity.ToTable("PhuongThucThanhToan");

            entity.Property(e => e.TenPhuongThuc).HasMaxLength(100);
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SanPham__FAC7442D42444B05");

            entity.ToTable("SanPham");

            entity.Property(e => e.Gia).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.HinhAnh).HasMaxLength(255);
            entity.Property(e => e.MoTa).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenSanPham).HasMaxLength(100);

            entity.HasOne(d => d.MaAdminNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaAdmin)
                .HasConstraintName("FK__SanPham__MaAdmin__571DF1D5");

            entity.HasOne(d => d.MaDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaDanhMuc)
                .HasConstraintName("FK__SanPham__MaDanhM__5629CD9C");
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(e => e.MaSize).HasName("PK__Sizes__A787E7EDC7A372CE");

            entity.Property(e => e.TenSize).HasMaxLength(20);
        });

        modelBuilder.Entity<SizeSanPham>(entity =>
        {
            entity.HasKey(e => new { e.MaSanPham, e.MaSize }).HasName("PK__SizeSanP__30BF3A5325C225A5");

            entity.ToTable("SizeSanPham");

            entity.Property(e => e.SoLuong).HasDefaultValue(0);

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SizeSanPhams)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SizeSanPh__MaSan__5CD6CB2B");

            entity.HasOne(d => d.MaSizeNavigation).WithMany(p => p.SizeSanPhams)
                .HasForeignKey(d => d.MaSize)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SizeSanPh__MaSiz__5DCAEF64");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
