using Microsoft.AspNetCore.Identity;
using MudEstoque.Models;

namespace MudEstoque.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityDataSeeder");

            try
            {
                // Criar Roles padrão
                string[] roles = ["Admin", "Operador"];
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        await roleManager.CreateAsync(new IdentityRole(role));
                        logger.LogInformation("Perfil {Role} criado com sucesso.", role);
                    }
                }

                // Criar Usuário Administrador padrão
                string adminEmail = "admin@mudestoque.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        NomeCompleto = "Administrador do Sistema",
                        EmailConfirmed = true,
                        Ativo = true,
                        DataCadastro = DateTime.UtcNow
                    };

                    var result = await userManager.CreateAsync(adminUser, "Admin@123Estoque");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation("Usuário administrador padrão criado com sucesso: {Email}", adminEmail);
                    }
                    else
                    {
                        logger.LogWarning("Falha ao criar usuário admin padrão: {Errors}", 
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro durante a inicialização dos dados do Identity.");
            }
        }
    }
}
