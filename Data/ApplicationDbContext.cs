using KTGK.Models;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<RoomType_BCS240030> RoomTypes => Set<RoomType_BCS240030>();
        public DbSet<Room_BCS240030> Rooms => Set<Room_BCS240030>();
        public DbSet<RoomImage_BCS240030> RoomImages => Set<RoomImage_BCS240030>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Đặt tên bảng theo đúng quy tắc của đề
            modelBuilder.Entity<RoomType_BCS240030>().ToTable("RoomTypes_BCS240030");
            modelBuilder.Entity<Room_BCS240030>().ToTable("Rooms_BCS240030");
            modelBuilder.Entity<RoomImage_BCS240030>().ToTable("RoomImages_BCS240030");

            // RoomType (1) - (n) Room
            modelBuilder.Entity<Room_BCS240030>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict); // chặn xóa RoomType đang có Room dùng

            // Room (1) - (n) RoomImage
            modelBuilder.Entity<RoomImage_BCS240030>()
                .HasOne(ri => ri.Room)
                .WithMany(r => r.RoomImages)
                .HasForeignKey(ri => ri.RoomId)
                .OnDelete(DeleteBehavior.Cascade); // xóa Room thì xóa luôn ảnh của nó

            // Tên phòng không được trùng trong cùng 1 loại phòng
            modelBuilder.Entity<Room_BCS240030>()
                .HasIndex(r => new { r.RoomTypeId, r.Name })
                .IsUnique();

            // Dữ liệu mẫu: 3 loại phòng
            modelBuilder.Entity<RoomType_BCS240030>().HasData(
                new RoomType_BCS240030 { Id = 1, Name = "Phòng đơn", Description = "Phòng dành cho 1 người" },
                new RoomType_BCS240030 { Id = 2, Name = "Phòng đôi", Description = "Phòng dành cho 2 người" },
                new RoomType_BCS240030 { Id = 3, Name = "Phòng VIP", Description = "Phòng đầy đủ tiện nghi" }
            );

            // Dữ liệu mẫu: 5 phòng
            modelBuilder.Entity<Room_BCS240030>().HasData(
                new Room_BCS240030 { Id = 1, Name = "P101", Price = 1500000, Area = 18, IsAvailable = true, RoomTypeId = 1, Description = "Tầng 1" },
                new Room_BCS240030 { Id = 2, Name = "P102", Price = 1600000, Area = 20, IsAvailable = false, RoomTypeId = 1, Description = "Tầng 1" },
                new Room_BCS240030 { Id = 3, Name = "P201", Price = 2200000, Area = 25, IsAvailable = true, RoomTypeId = 2, Description = "Tầng 2" },
                new Room_BCS240030 { Id = 4, Name = "P202", Price = 2300000, Area = 28, IsAvailable = true, RoomTypeId = 2, Description = "Tầng 2" },
                new Room_BCS240030 { Id = 5, Name = "P301", Price = 3500000, Area = 35, IsAvailable = true, RoomTypeId = 3, Description = "Tầng 3 - VIP" }
            );
        }
    }
}
