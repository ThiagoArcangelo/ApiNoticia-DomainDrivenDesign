using ApiDDD.API.Models;
using ApiDDD.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiDDD.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly IAplicacaoUsuario _IAplicacaoUsuario;

    public UsuarioController(IAplicacaoUsuario iAplicacaoUsuario)
    {
        _IAplicacaoUsuario = iAplicacaoUsuario; 
    }

    [AllowAnonymous]
    [Produces("application/json")]
    [HttpPost("/api/CriarToken")]
    public async Task<IActionResult> CriarToken([FromBody] Login login)
    {
        if (string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.senha))
            return Unauthorized();
    }
}
