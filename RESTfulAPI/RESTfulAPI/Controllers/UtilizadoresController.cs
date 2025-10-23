using RESTfulAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using RESTfulAPI.Data;
using RESTfulAPI.Models;

namespace RESTfulAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UtilizadoresController : ControllerBase
{
    private readonly IConfiguration _config;
   

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public UtilizadoresController(IConfiguration config, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _config = config;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpPost("[action]")]
    [ProducesResponseType(StatusCodes.Status201Created)] 
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegistarUser([FromBody] RegisterModel model)
    {
        Console.WriteLine($"Recebido request para RegistarUser: {model}");

        var utilizadorExiste = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
        if (utilizadorExiste is not null)
        {
            return BadRequest("Já existe um utilizador com este email");
        }

        var novoUtilizador = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Nome = model.Nome,
            Apelido = model.Apelido,
            NIF = model.NIF
        };

        var result = await _userManager.CreateAsync(novoUtilizador, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(novoUtilizador, "Cliente");
            return StatusCode(StatusCodes.Status201Created);
        }

        return BadRequest(result.Errors);
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> LoginUser([FromBody] LoginModel model)
    {
        var utilizadorAtual = await _userManager.FindByEmailAsync(model.Email);
        if (utilizadorAtual is null)
        {
            return NotFound("Utilizador não encontrado");
        }

        // ************ Logar com Identity
        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            var tempUser = await _userManager.FindByEmailAsync(model.Email);
            var userRoles = await _userManager.GetRolesAsync(tempUser);
            
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email , model.Email),
                new Claim(ClaimTypes.Role, userRoles[0]!)
            };

            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(30),
                signingCredentials: credentials);

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return new ObjectResult(new
            {
                accesstoken = jwt,
                tokentype = "bearer",
                utilizadorid = utilizadorAtual.Id,
                utilizadornome = utilizadorAtual.Nome
            });
        }
        else
        {
            return BadRequest("Erro: Login Inválido!");
        }
    }

}
