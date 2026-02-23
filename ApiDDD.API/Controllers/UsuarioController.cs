using ApiDDD.API.Models;
using ApiDDD.API.Suporte;
using ApiDDD.API.Token;
using ApiDDD.Application.Interfaces;
using ApiDDD.Entities.Entities;
using ApiDDD.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace ApiDDD.API.Controllers;

//[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly IAplicacaoUsuario _IAplicacaoUsuario;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    private string Token(string id = "1")
    {
        TokenJWT token = new TokenJwtBuilder()
                .AddSecurityKey(JwtSecurityKey.Create(Utils.ChaveSecreta))
                .AddSubject("ByteABit Soft")
                .AddIssuer("Teste.Security.Bearer")
                .AddAudience("Text.Security.Bearer")
                .AddClaim("UsuarioAPINumero", "1")
                .AddExpiry(5)
                .Builder();

        return token.value;
    }

    public UsuarioController(IAplicacaoUsuario iAplicacaoUsuario, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _IAplicacaoUsuario = iAplicacaoUsuario;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    #region Personalizado - Preterido a implementação com Identity Abaixo

    [AllowAnonymous]
    [Produces("application/json")]
    [HttpPost("/api/CriarToken")]
    public async Task<IActionResult> CriarToken([FromBody] Login login)
    {
        if (string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.senha))
            return Unauthorized();

        bool resultado = await _IAplicacaoUsuario.ExisteUsuario(login.email, login.senha);

        if (resultado)
        {
            return Ok(Token());
        }
        else
        {
            return Unauthorized();
        }
    }

    [Produces("application/json")]
    [HttpPost("/api/AdicionarUsuario")]
    public async Task<IActionResult> AdicionarUsuario([FromBody] Login login)
    {
        if (string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.senha))
            return Unauthorized();

        var resultado = await _IAplicacaoUsuario.AdicionarUsuario(login.email, login.senha, login.idade, login.celular);

        if (resultado)
            return Ok("Adicionado com sucesso");
        else
            return BadRequest("Erro ao adicionar usuário");
    }

    #endregion Personalizado - Preterido a implementação com Identity Abaixo

    [AllowAnonymous]
    [Produces("application/json")]
    [HttpPost("/api/CriarTokenIdentity")]
    public async Task<IActionResult> CriarTokenIdentity([FromBody] Login login)
    {
        if (string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.senha))
            return Unauthorized();

        var resultado = await _signInManager.PasswordSignInAsync(login.email, login.senha, false, lockoutOnFailure: false);

        if (resultado.Succeeded)
        {
            var idUsuario = await _IAplicacaoUsuario.RetornaIdUsuario(login.email);

            return Ok(Token(idUsuario));
        }
        else
        {
            return Unauthorized();
        }
    }

    [AllowAnonymous]
    [Produces("application/json")]
    [HttpPost("/api/AdicionarusuarioIdentity")]
    public async Task<IActionResult> AdicionarUsuarioIdentity([FromBody] Login login)
    {
        if (string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.senha))
            return BadRequest("Login ou Senha não informados!");

        var user = new ApplicationUser
        {
            UserName = login.email,
            Email = login.email,
            Celular = login.celular,
            Tipo = TipoUsuario.Comum
        };

        var resultado = await _userManager.CreateAsync(user, login.senha);

        if (resultado.Errors.Any())
            return BadRequest(resultado.Errors);

        // Geração de confirmação
        var userId = await _userManager.GetUserIdAsync(user);
        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        // Retorno email
        code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        var resultado2 = await _userManager.ConfirmEmailAsync(user, code);

        return resultado2.Succeeded ? Ok("Usuário adicionado com sucesso !") : BadRequest("Erro ao ocnfirmar usuário!");
    }
}