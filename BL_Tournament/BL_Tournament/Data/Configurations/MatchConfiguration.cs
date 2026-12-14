using BL_Tournament.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Tournament.Data.Configurations
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.ToTable("Matches", m =>
            {
                m.HasCheckConstraint("CK_Matches_DifferentParticipants", "[HomeParticipantId] <> [AwayParticipantId]");
                m.HasCheckConstraint("CK_Matches_RoundNumber", "[RoundNumber] >= 1");
                m.HasCheckConstraint("CK_Matches_ScoresNonNegative", "([HomeScore] IS NULL OR [HomeScore] >= 0) AND ([AwayScore] IS NULL OR [AwayScore] >= 0)");
            });

            builder.HasKey(m => m.Id)
                   .HasName("PK_Matches");

            builder.Property(m => m.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(m => m.RoundNumber)
                   .IsRequired();

            builder.Property(m => m.ScheduledDate)
                   .IsRequired(false)
                   .HasColumnType("datetime2");

            builder.Property(m => m.HomeScore)
                   .IsRequired(false);

            builder.Property(m => m.AwayScore)
                   .IsRequired(false);

            builder.Property(m => m.IsPlayed)
                   .IsRequired()
                   .HasDefaultValue(false);

            builder.Property(m => m.TournamentId)
                   .IsRequired();

            builder.Property(m => m.HomeParticipantId)
                   .IsRequired();

            builder.Property(m => m.AwayParticipantId)
                   .IsRequired();

            // Indexes
            builder.HasIndex(m => new { m.TournamentId, m.RoundNumber })
                   .HasDatabaseName("IX_Matches_Tournament_Round");

            builder.HasIndex(m => m.HomeParticipantId)
                   .HasDatabaseName("IX_Matches_HomeParticipantId");

            builder.HasIndex(m => m.AwayParticipantId)
                   .HasDatabaseName("IX_Matches_AwayParticipantId");

            // Relationships
            builder.HasOne(m => m.Tournament)
                   .WithMany(t => t.Matches)
                   .HasForeignKey(m => m.TournamentId)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Matches_Tournaments");

            builder.HasOne(m => m.HomeParticipant)
                   .WithMany(p => p.HomeMatches)
                   .HasForeignKey(m => m.HomeParticipantId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Matches_Participants_Home");

            builder.HasOne(m => m.AwayParticipant)
                   .WithMany(p => p.AwayMatches)
                   .HasForeignKey(m => m.AwayParticipantId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Matches_Participants_Away");
        }
    }
}
