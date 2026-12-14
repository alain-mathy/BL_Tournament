using BL_Tournament.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Tournament.Data.Configurations
{
    public class TournamentConfiguration : IEntityTypeConfiguration<Tournament>
    {
        public void Configure(EntityTypeBuilder<Tournament> builder)
        {
            builder.ToTable("Tournaments", t =>
            {
                t.HasCheckConstraint("CK_Tournaments_Dates", "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
                t.HasCheckConstraint("CK_Tournaments_MaxParticipants", "[MaxParticipants] >= 2");
            });

            builder.HasKey(t => t.Id)
                   .HasName("PK_Tournaments");

            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.Description)
                   .IsRequired(false)
                   .HasMaxLength(500);

            builder.Property(t => t.Discipline)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(t => t.StartDate)
                   .IsRequired()
                   .HasColumnType("datetime2");

            builder.Property(t => t.EndDate)
                   .IsRequired(false)
                   .HasColumnType("datetime2");

            builder.Property(t => t.MaxParticipants)
                   .IsRequired()
                   .HasDefaultValue(16);

            builder.Property(t => t.PointsWin)
                   .IsRequired()
                   .HasDefaultValue(3);

            builder.Property(t => t.PointsDraw)
                   .IsRequired()
                   .HasDefaultValue(1);

            builder.Property(t => t.PointsLoss)
                   .IsRequired()
                   .HasDefaultValue(0);

            builder.Property(t => t.IsFinished)
                   .IsRequired()
                   .HasDefaultValue(false);

            builder.Property(t => t.CreatedAt)
                   .IsRequired()
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(t => t.ManagerId)
                   .IsRequired();

            // Indexes
            builder.HasIndex(t => t.Name)
                   .HasDatabaseName("IX_Tournaments_Name");

            builder.HasIndex(t => t.StartDate)
                   .HasDatabaseName("IX_Tournaments_StartDate");

            builder.HasIndex(t => t.ManagerId)
                   .HasDatabaseName("IX_Tournaments_ManagerId");

            // Relationships
            builder.HasOne(t => t.Manager)
                   .WithMany(u => u.ManagedTournaments)
                   .HasForeignKey(t => t.ManagerId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Tournaments_Users_Manager");
        }
    }
}
