using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PCM.API.Models.Entities;

namespace PCM.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<_123_Members> _123_Members { get; set; }
        public DbSet<_123_WalletTransactions> _123_WalletTransactions { get; set; }
        public DbSet<_123_Courts> _123_Courts { get; set; }
        public DbSet<_123_Bookings> _123_Bookings { get; set; }
        public DbSet<_123_Tournaments> _123_Tournaments { get; set; }
        public DbSet<_123_TournamentParticipants> _123_TournamentParticipants { get; set; }
        public DbSet<_123_Matches> _123_Matches { get; set; }
        public DbSet<_123_Notifications> _123_Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<_123_Members>().ToTable("123_Members");
            builder.Entity<_123_WalletTransactions>().ToTable("123_WalletTransactions");
            builder.Entity<_123_Courts>().ToTable("123_Courts");
            builder.Entity<_123_Bookings>().ToTable("123_Bookings");
            builder.Entity<_123_Tournaments>().ToTable("123_Tournaments");
            builder.Entity<_123_TournamentParticipants>().ToTable("123_TournamentParticipants");
            builder.Entity<_123_Matches>().ToTable("123_Matches");
            builder.Entity<_123_Notifications>().ToTable("123_Notifications");

            ConfigureRelationships(builder);
            ConfigureIndexes(builder);
            SeedData(builder);
        }

        private void ConfigureRelationships(ModelBuilder builder)
        {
            builder.Entity<_123_Members>()
                .HasOne(m => m.User)
                .WithOne(u => u.Member)
                .HasForeignKey<_123_Members>(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Members>()
                .HasMany(m => m.Transactions)
                .WithOne(t => t.Member)
                .HasForeignKey(t => t.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Members>()
                .HasMany(m => m.Bookings)
                .WithOne(b => b.Member)
                .HasForeignKey(b => b.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Courts>()
                .HasMany(c => c.Bookings)
                .WithOne(b => b.Court)
                .HasForeignKey(b => b.CourtId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Bookings>()
                .HasOne(b => b.Transaction)
                .WithOne(t => t.Booking)
                .HasForeignKey<_123_WalletTransactions>(t => t.RelatedBookingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Tournaments>()
                .HasMany(t => t.Participants)
                .WithOne(p => p.Tournament)
                .HasForeignKey(p => p.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Tournaments>()
                .HasMany(t => t.Matches)
                .WithOne(m => m.Tournament)
                .HasForeignKey(m => m.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Members>()
                .HasMany(m => m.Notifications)
                .WithOne(n => n.Receiver)
                .HasForeignKey(n => n.ReceiverId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<_123_Bookings>()
                .HasOne(b => b.ParentBooking)
                .WithMany(b => b.ChildBookings)
                .HasForeignKey(b => b.ParentBookingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Matches>()
                .HasOne(m => m.NextMatch)
                .WithMany()
                .HasForeignKey(m => m.NextMatchId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== FIX LỖI TEAM PLAYERS =====
            builder.Entity<_123_Matches>()
                .HasOne(m => m.Team1Player1)
                .WithMany()
                .HasForeignKey(m => m.Team1Player1Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Matches>()
                .HasOne(m => m.Team1Player2)
                .WithMany()
                .HasForeignKey(m => m.Team1Player2Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Matches>()
                .HasOne(m => m.Team2Player1)
                .WithMany()
                .HasForeignKey(m => m.Team2Player1Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<_123_Matches>()
                .HasOne(m => m.Team2Player2)
                .WithMany()
                .HasForeignKey(m => m.Team2Player2Id)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureIndexes(ModelBuilder builder)
        {
            builder.Entity<_123_Bookings>()
                .HasIndex(b => new { b.CourtId, b.StartTime, b.EndTime });

            builder.Entity<_123_WalletTransactions>()
                .HasIndex(t => new { t.MemberId, t.CreatedDate });

            builder.Entity<_123_TournamentParticipants>()
                .HasIndex(p => new { p.TournamentId, p.MemberId })
                .IsUnique();

            builder.Entity<_123_Notifications>()
                .HasIndex(n => new { n.ReceiverId, n.IsRead, n.CreatedDate });
        }

        private void SeedData(ModelBuilder builder)
        {
            builder.Entity<_123_Courts>().HasData(
                new _123_Courts { Id = 1, Name = "Sân 1", Description = "Sân trong nhà", PricePerHour = 200000, IsActive = true },
                new _123_Courts { Id = 2, Name = "Sân 2", Description = "Sân ngoài trời", PricePerHour = 150000, IsActive = true },
                new _123_Courts { Id = 3, Name = "Sân 3", Description = "Sân VIP", PricePerHour = 300000, IsActive = true },
                new _123_Courts { Id = 4, Name = "Sân 4", Description = "Sân tập luyện", PricePerHour = 100000, IsActive = true }
            );

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "2", Name = "Member", NormalizedName = "MEMBER" },
                new IdentityRole { Id = "3", Name = "Treasurer", NormalizedName = "TREASURER" },
                new IdentityRole { Id = "4", Name = "Referee", NormalizedName = "REFEREE" }
            );
        }
    }
}
