using BL_Tournament.Entities;
using BL_Tournament.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Tournament.Data.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id)
                   .HasName("PK_Roles");

            builder.Property(r => r.Id)
                   .ValueGeneratedNever(); // IDs are strictly driven by UserRole enum

            builder.Property(r => r.Name)
                   .IsRequired()
                   .HasMaxLength(30);

            builder.Property(r => r.Description)
                   .IsRequired(false)
                   .HasMaxLength(200);

            builder.HasIndex(r => r.Name)
                   .IsUnique()
                   .HasDatabaseName("UX_Roles_Name");

            builder.HasData(
                new Role
                {
                    Id = (int)UserRole.Admin,
                    Name = nameof(UserRole.Admin),
                    Description = "Full system access and user management"
                },
                new Role
                {
                    Id = (int)UserRole.TournamentManager,
                    Name = nameof(UserRole.TournamentManager),
                    Description = "Can create and manage tournaments and match results"
                },
                new Role
                {
                    Id = (int)UserRole.Player,
                    Name = nameof(UserRole.Player),
                    Description = "Can participate in tournaments and view standings"
                }
            );
        }
    }
}
