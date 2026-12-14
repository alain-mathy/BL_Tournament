using BL_Tournament.Entities;
using BL_Tournament.Security;
using BL_Tournament.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace BL_Tournament.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id)
                   .HasName("PK_Users");

            builder.Property(u => u.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(u => u.FirstName)
                   .IsRequired()
                   .HasMaxLength(60);

            builder.Property(u => u.LastName)
                   .IsRequired()
                   .HasMaxLength(60);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(u => u.ImageUrl)
                   .IsRequired(false)
                   .HasMaxLength(500);

            builder.Property(u => u.DateOfBirth)
                   .IsRequired(false)
                   .HasColumnType("date");

            builder.Property(u => u.Street)
                   .IsRequired(false)
                   .HasMaxLength(150);

            builder.Property(u => u.HouseNumber)
                   .IsRequired(false)
                   .HasMaxLength(20);

            builder.Property(u => u.PostalCode)
                   .IsRequired(false)
                   .HasMaxLength(20);

            builder.Property(u => u.City)
                   .IsRequired(false)
                   .HasMaxLength(100);

            builder.Property(u => u.CreatedAt)
                   .IsRequired()
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(u => u.UpdatedAt)
                   .IsRequired(false)
                   .HasColumnType("datetime2");

            builder.Property(u => u.LastLogin)
                   .IsRequired(false)
                   .HasColumnType("datetime2");

            builder.Property(u => u.IsDeleted)
                   .IsRequired()
                   .HasDefaultValue(false);

            builder.Property(u => u.RoleId)
                   .IsRequired()
                   .HasDefaultValue((int)UserRole.Player); // Default to Player

            // Global query filter for soft delete
            builder.HasQueryFilter(u => !u.IsDeleted);

            // Indexes
            builder.HasIndex(u => u.Email)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0")
                   .HasDatabaseName("UX_Users_Email");

            builder.HasIndex(u => u.RoleId)
                   .HasDatabaseName("IX_Users_RoleId");

            // Relationships
            builder.HasOne(u => u.Role)
                   .WithMany(r => r.Users)
                   .HasForeignKey(u => u.RoleId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Users_Roles");

            // Seed Admin user
            string adminPasswordHash = GetDeterministicSnapshotHash("Test1234?");

            builder.HasData(new User
            {
                Id = 1,
                RoleId = (int)UserRole.Admin,
                FirstName = "Admin",
                LastName = "System",
                Email = "admin@admin.com",
                PasswordHash = adminPasswordHash,
                CreatedAt = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc),
                IsDeleted = false
            });
        }

        /// <summary>
        /// Generates a static, deterministic PBKDF2 hash using a fixed salt for seeding stability.
        /// </summary>
        private static string GetDeterministicSnapshotHash(string password)
        {
            // 32-byte fixed static salt exclusively for the seed snapshot
            byte[] staticSalt = Encoding.UTF8.GetBytes("StaticSeedSaltForCollectAndGo123");

            int iterations = 350000;
            int keySize = 64;

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                staticSalt,
                iterations,
                HashAlgorithmName.SHA512,
                keySize);

            return $"{Convert.ToBase64String(staticSalt)}.{Convert.ToBase64String(hash)}";
        }
    }
}
