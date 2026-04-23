using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Academico.Models; // Onde está seu BibliotecaContext

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DOS SERVIÇOS (Tudo antes do builder.Build) ---

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<BibliotecaContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    
    // Definindo a versão manualmente, o Pomelo não tenta chamar o método que falta no .NET 10
    var serverVersion = new MySqlServerVersion(new Version(8, 0, 31)); 
    
    options.UseMySql(connectionString, serverVersion);
});

// ADICIONADO: Configuração do Identity (Necessário para o Seeder e Roles)
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>() // Essencial para o [Authorize(Roles = "Admin")]
.AddEntityFrameworkStores<BibliotecaContext>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SomenteAdmin", policy => policy.RequireRole("Admin"));
});

// --- 2. CRIAÇÃO DO APP ---

var app = builder.Build();

// --- 3. EXECUÇÃO DO SEEDER (Após o Build) ---

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.EnsurePopulated(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao popular o banco de dados.");
    }
}

// --- 4. MIDDLEWARES (Configuração do Pipeline) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Substituí MapStaticAssets por UseStaticFiles se der erro de versão

app.UseRouting();

app.UseAuthentication(); // ADICIONADO: Essencial para Login
app.UseAuthorization();  // ADICIONADO: Essencial para Permissões

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Necessário para as telas padrão do Identity

app.Run();