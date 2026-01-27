    using Microsoft.AspNetCore.Identity;
using PCM.API.Models.Entities;
using PCM.API.Models.Enums;

namespace PCM.API.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            await CreateRoles(roleManager);

            // Create admin user
            await CreateAdminUser(userManager);

            // Seed other data
            await SeedCourts(context);
            await SeedMembers(context, userManager);
            await SeedTournaments(context);
        }

        private static async Task CreateRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Member", "Treasurer", "Referee" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task CreateAdminUser(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@pcm.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    FullName = "Admin User",
                    PhoneNumber = "0987654321",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRolesAsync(adminUser, new[] { "Admin", "Treasurer" });
                }
            }
        }

        private static async Task SeedCourts(ApplicationDbContext context)
        {
            if (!context._123_Courts.Any())
            {
                var courts = new List<_123_Courts>
                {
                    new _123_Courts { Name = "Sân 1", Description = "Sân trong nhà", PricePerHour = 200000, IsActive = true },
                    new _123_Courts { Name = "Sân 2", Description = "Sân ngoài trời", PricePerHour = 150000, IsActive = true },
                    new _123_Courts { Name = "Sân 3", Description = "Sân VIP", PricePerHour = 300000, IsActive = true },
                    new _123_Courts { Name = "Sân 4", Description = "Sân tập luyện", PricePerHour = 100000, IsActive = true }
                };

                await context._123_Courts.AddRangeAsync(courts);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedMembers(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            if (!context._123_Members.Any())
            {
                // Create sample members
                for (int i = 1; i <= 5; i++)
                {
                    var memberUser = new ApplicationUser
                    {
                        UserName = $"member{i}",
                        Email = $"member{i}@pcm.com",
                        FullName = $"Member {i}",
                        PhoneNumber = $"098765432{i}",
                        CreatedDate = DateTime.UtcNow,
                        IsActive = true
                    };

                    var result = await userManager.CreateAsync(memberUser, "Member@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(memberUser, "Member");

                        var member = new _123_Members
                        {
                            UserId = memberUser.Id,
                            FullName = memberUser.FullName,
                            JoinDate = DateTime.UtcNow,
                            RankLevel = 1000 + (i * 10),
                            IsActive = true,
                            WalletBalance = 2000000 * i,
                            Tier = (MemberTier)(i % 4),
                            TotalSpent = 1000000 * i,
                            PhoneNumber = memberUser.PhoneNumber
                        };

                        await context._123_Members.AddAsync(member);
                    }
                }

                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedTournaments(ApplicationDbContext context)
        {
            if (!context._123_Tournaments.Any())
            {
                var tournament = new _123_Tournaments
                {
                    Name = "Summer Open 2024",
                    Description = "Giải đấu mùa hè 2024",
                    StartDate = DateTime.UtcNow.AddDays(30),
                    EndDate = DateTime.UtcNow.AddDays(37),
                    Format = TournamentFormat.Knockout,
                    Status = TournamentStatus.Open,
                    EntryFee = 500000,
                    PrizePool = 5000000,
                    MaxParticipants = 16,
                    RegistrationDeadline = DateTime.UtcNow.AddDays(20),
                    CreatedDate = DateTime.UtcNow
                };

                await context._123_Tournaments.AddAsync(tournament);
                await context.SaveChangesAsync();
            }
        }
    }
}