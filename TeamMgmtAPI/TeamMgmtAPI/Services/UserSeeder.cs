using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

public static class UserSeeder
{
    public static async Task SeedAdminUser(UserManager<ApplicationUser> userManager)
    {
        string adminUserName = "AdminTeamMgmt";
        string adminEmail = "adminteam@gmail.com";
        string adminPassword = "Admin@123"; 

        // Check if admin user exists
        var adminUser = await userManager.FindByEmailAsync(adminUserName);

        if (adminUser == null)
        {
            var newAdmin = new ApplicationUser
            {
                UserName = adminUserName,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(newAdmin, adminPassword);

            if (result.Succeeded)
            {
                // Assign Admin role
                await userManager.AddToRoleAsync(newAdmin, "ADMIN");
            }
        }
    }

    public static async Task SeedPlayersFromDb(UserManager<ApplicationUser> userManager, TeamMgmtContext ctx)
    {
        var players = ctx.Players.ToList();

        foreach (var p in players)
        {
            var existing = await userManager.FindByNameAsync(p.name);
            if (existing != null) continue;

            // For first-time seeding, you may assign a temporary password
            var tempPassword = "Player@123"; // ❗ must force reset on first login

            var appUser = new ApplicationUser
            {
                UserName = p.name,
                Email = $"{p.name}@players.example.com",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(appUser, tempPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(appUser, "PLAYER");
            }
            else
            {
                Console.WriteLine($"Failed to create user for {p.name}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }

}
