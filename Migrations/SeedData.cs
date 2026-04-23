using Microsoft.AspNetCore.Identity;

public static class SeedData
{
    public static async Task EnsurePopulated(IServiceProvider serviceProvider)
    {
        // Resolve o RoleManager e o UserManager do contêiner de serviços
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        // 1. Criar a Role "Admin" se ela não existir
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // 2. Criar o usuário Admin padrão
        var adminEmail = "admin@centralcursos.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            // Define uma senha forte para o admin inicial
            var result = await userManager.CreateAsync(adminUser, "Admin@123Central");

            if (result.Succeeded)
            {
                // 3. Atribui a Role "Admin" ao novo usuário
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}