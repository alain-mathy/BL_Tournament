using BL_Tournament.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Tournament.Data.Configurations
{
    public class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
    {
        public void Configure(EntityTypeBuilder<Participant> builder)
        {
            builder.ToTable("Participants");

            builder.HasKey(p => p.Id)
                   .HasName("PK_Participants");

            builder.Property(p => p.DisplayName)
                   .IsRequired()
                   .HasMaxLength(80);

            builder.Property(p => p.ShortTag)
                   .IsRequired(false)
                   .HasMaxLength(10);

            builder.Property(p => p.RegisteredAt)
                   .IsRequired()
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(p => p.TournamentId)
                   .IsRequired();

            builder.Property(p => p.UserId)
                   .IsRequired(false);

            // Prevent duplicate participant names within the same tournament
            builder.HasIndex(p => new { p.TournamentId, p.DisplayName })
                   .IsUnique()
                   .HasDatabaseName("UX_Participants_Tournament_DisplayName");

            // Prevent the same registered user from joining the same tournament twice
            builder.HasIndex(p => new { p.TournamentId, p.UserId })
                   .IsUnique()
                   .HasFilter("[UserId] IS NOT NULL")
                   .HasDatabaseName("UX_Participants_Tournament_User");

            // Relationships
            builder.HasOne(p => p.Tournament)
                   .WithMany(t => t.Participants)
                   .HasForeignKey(p => p.TournamentId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Participants_Tournaments");

            builder.HasOne(p => p.User)
                   .WithMany(u => u.Participations)
                   .HasForeignKey(p => p.UserId)
                   .OnDelete(DeleteBehavior.SetNull)
                   .HasConstraintName("FK_Participants_Users");
        }
    }
}
