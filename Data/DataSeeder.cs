using Microsoft.AspNetCore.Identity;

namespace Befit.Data
{
    public static class DataSeeder
    {
        public static void SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.RoleExistsAsync("Admin").Result)
            {
                var role = new IdentityRole("Admin");
                roleManager.CreateAsync(role).Wait();
            }
        }
    }
}
