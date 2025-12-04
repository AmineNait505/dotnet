using Microsoft.AspNetCore.Identity;

public class DbInitializer
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public DbInitializer(UserManager<IdentityUser> userManager,
                         RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task Seed()
    {
        // ---------------------------
        // 1. CREATE ADMIN ROLE
        // ---------------------------
        if (!await _roleManager.RoleExistsAsync("Admin"))
        {
            await _roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // ---------------------------
        // 2. CREATE ADMIN USER
        // ---------------------------
        var adminEmail = "admin@site.com";
        var adminPassword = "Admin123!";

        var admin = await _userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            await _userManager.CreateAsync(admin, adminPassword);
        }

        // ---------------------------
        // 3. ASSIGN ROLE
        // ---------------------------
        if (!await _userManager.IsInRoleAsync(admin, "Admin"))
        {
            await _userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
