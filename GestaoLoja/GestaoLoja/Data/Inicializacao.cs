using Microsoft.AspNetCore.Identity;

namespace GestaoLoja.Data
{
	public static class Inicializacao
	{
		public static async Task CriaDadosIniciais(UserManager<ApplicationUser> userManager,
			RoleManager<IdentityRole> roleManager)
		{
            //Adicionar Roles
            string[] roles = { "Admin", "Funcionario", "Cliente" };
			foreach (var role in roles)
			{
				if (!await roleManager.RoleExistsAsync(role))
				{
					IdentityRole roleRole = new IdentityRole(role);
					await roleManager.CreateAsync(roleRole);
				}
			}

            //Adicionar Utilizador Administrador
            var defaultUser = new ApplicationUser
            {
                UserName = "admin@localhost.com",
                Email = "admin@localhost.com",
                Nome = "Administrador",
                Apelido = "Local",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                Status = "Ativo"  
            };

            if (userManager.Users.All(u => u.Id != defaultUser.Id))
			{
				var user = await userManager.FindByEmailAsync(defaultUser.Email);
				if (user == null)
				{
                    //Adicionar default User
                    await userManager.CreateAsync(defaultUser, "Is3C..00");
					await userManager.AddToRoleAsync(defaultUser, "Admin");
				}
			}
		}
	}
}
