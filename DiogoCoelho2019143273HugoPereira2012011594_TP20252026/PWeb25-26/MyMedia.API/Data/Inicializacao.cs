using Microsoft.AspNetCore.Identity;
using MyMedia.API.Entities;

namespace MyMedia.API.Data
{
    public class Inicializacao
    {
        public static async Task CriaDadosIniciais(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // criar roles
            string[] roles = ["Admin", "Funcionario", "Fornecedor", "Cliente"];

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    IdentityRole roleRole = new IdentityRole();
                    await roleManager.CreateAsync(roleRole);
                }

            }

            // cria um admin default se não existir (username/email: admin@local / password: Admin123!)
            var defaultUser = new ApplicationUser
            {
                UserName = "admin@local",
                Email = "admin@local",
                Nome = "Admin Default",
                Apelido = "Admin",
                Ativo = true
            };

            if (await userManager.FindByEmailAsync(defaultUser.Email) == null)
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Admin123!");
                    await userManager.AddToRoleAsync(defaultUser, "Admin");
                }
            }
        }
    }
}