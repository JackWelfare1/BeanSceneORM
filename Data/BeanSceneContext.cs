using BeanSceneORM.Models;
using Microsoft.EntityFrameworkCore;

namespace BeanSceneORM.Data
{
    public class BeanSceneContext : DbContext
    {
        public DbSet<Sitting> Sittings { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<RestaurantTable> Tables { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Update the connection string for your own SQL Server instance
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=BeanSceneORM;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===================== SITTING =====================
            modelBuilder.Entity<Sitting>(entity =>
            {
                entity.ToTable("Sitting");
                entity.HasKey(s => s.SittingID);
                entity.Property(s => s.SittingType).HasMaxLength(20).IsRequired();
                entity.Property(s => s.Capacity).IsRequired();
                entity.HasCheckConstraint("CK_Sitting_Type",
                    "SittingType IN ('Breakfast','Lunch','Dinner','Special Event')");
                entity.HasCheckConstraint("CK_Sitting_Capacity", "Capacity > 0");
            });

            // ===================== GUEST =====================
            modelBuilder.Entity<Guest>(entity =>
            {
                entity.ToTable("Guest");
                entity.HasKey(g => g.GuestID);
                entity.Property(g => g.Email).HasMaxLength(100).IsRequired();
                entity.HasIndex(g => g.Email).IsUnique();

                // One-to-one: Guest <-> User (optional)
                entity.HasOne(g => g.User)
                      .WithOne(u => u.Guest)
                      .HasForeignKey<User>(u => u.GuestID)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // ===================== USER =====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(u => u.UserID);
                entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasCheckConstraint("CK_User_Role",
                    "Role IN ('Manager','Staff','Member')");
            });

            // ===================== AREA =====================
            modelBuilder.Entity<Area>(entity =>
            {
                entity.ToTable("Area");
                entity.HasKey(a => a.AreaID);
                entity.Property(a => a.AreaName).HasMaxLength(50).IsRequired();
                entity.HasIndex(a => a.AreaName).IsUnique();
                entity.HasCheckConstraint("CK_Area_Name",
                    "AreaName IN ('Main','Outside','Balcony')");
            });

            // ===================== RESTAURANT TABLE =====================
            modelBuilder.Entity<RestaurantTable>(entity =>
            {
                entity.ToTable("Table");   // maps to the SQL Server [Table] table
                entity.HasKey(t => t.TableID);
                entity.Property(t => t.TableName).HasMaxLength(10).IsRequired();
                entity.HasIndex(t => t.TableName).IsUnique();

                entity.HasOne(t => t.Area)
                      .WithMany(a => a.Tables)
                      .HasForeignKey(t => t.AreaID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===================== RESERVATION =====================
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.ToTable("Reservation");
                entity.HasKey(r => r.ReservationID);
                entity.Property(r => r.Source).HasMaxLength(20).IsRequired();
                entity.Property(r => r.Status).HasMaxLength(15).IsRequired().HasDefaultValue("Pending");
                entity.Property(r => r.Notes).HasMaxLength(500);

                entity.HasCheckConstraint("CK_Reservation_Status",
                    "Status IN ('Pending','Confirmed','Seated','Completed','Cancelled')");
                entity.HasCheckConstraint("CK_Reservation_Source",
                    "Source IN ('Online','Mobile','In-Person','Email','Phone')");
                entity.HasCheckConstraint("CK_Reservation_GuestCount", "GuestCount > 0");

                entity.HasOne(r => r.Sitting)
                      .WithMany(s => s.Reservations)
                      .HasForeignKey(r => r.SittingID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Guest)
                      .WithMany(g => g.Reservations)
                      .HasForeignKey(r => r.GuestID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.User)
                      .WithMany(u => u.Reservations)
                      .HasForeignKey(r => r.UserID)
                      .OnDelete(DeleteBehavior.SetNull);

                // Many-to-many: Reservation <-> RestaurantTable via ReservationTable join table
                entity.HasMany(r => r.Tables)
                      .WithMany(t => t.Reservations)
                      .UsingEntity(j => j.ToTable("ReservationTable"));
            });
        }
    }
}
