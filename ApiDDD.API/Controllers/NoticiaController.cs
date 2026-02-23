using ApiDDD.API.Models;
using ApiDDD.Application.Interfaces;
using ApiDDD.Entities.Entities;
using ApiDDD.Entities.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiDDD.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NoticiaController : ControllerBase
{
    private readonly IAplicacaoNoticia _IAplicacaoNoticia;

    /// <summary>
    /// Retorna usuário logado
    /// </summary>
    /// <returns></returns>
    private async Task<string> RetornaIdUsuarioLogado()
    {
        if (User != null)
        {
            var idUsuario = User.FindFirst("idUsuario");

            return idUsuario.Value;
        }
        else
        {
            return string.Empty;
        }
    }


    public NoticiaController(IAplicacaoNoticia IAplicacaoNoticia)
    {
        _IAplicacaoNoticia = IAplicacaoNoticia;
    }

    [Authorize]
    [Produces("apllication/json")]
    [HttpGet("/api/ListaNoticias")]
    public async Task<List<Noticia>> ListarNoticias()
    {
        return await _IAplicacaoNoticia.ListarNoticiasAtivas();
    }

    [Authorize]
    [Produces("application/json")]
    [HttpPost("/api/AdicionaNoticia")]
    public async Task<List<Notifica>> AdicionaNoticia(NoticiaModel noticia)
    {
        var novaNoticia = new Noticia();

        novaNoticia.Titulo = noticia.Titulo;
        novaNoticia.Informacao = noticia.Informacao;

        novaNoticia.UserId = await RetornaIdUsuarioLogado();

        await _IAplicacaoNoticia.AdicionaNoticia(novaNoticia);

        return novaNoticia.Notificacoes;
    }

    [Authorize]
    [Produces("application/json")]
    [HttpPut("/api/AtualizaNoticia")]
    public async Task<List<Notifica>> AtualizaNoticia(NoticiaModel noticia)
    {
        var novaNoticia = await _IAplicacaoNoticia.BuscarPorId(noticia.IdNoticia);

        novaNoticia.Titulo = noticia.Titulo;
        novaNoticia.Informacao = noticia.Informacao;

        novaNoticia.UserId = await RetornaIdUsuarioLogado();

        await _IAplicacaoNoticia.AtualizaNoticia(novaNoticia);

        return novaNoticia.Notificacoes;
    }

    [Authorize]
    [Produces("application/json")]
    [HttpDelete("/api/ExcluirNoticia")]
    public async Task<List<Notifica>> ExcluirNoticia(NoticiaModel noticia)
    {
        var novaNoticia = await _IAplicacaoNoticia.BuscarPorId(noticia.IdNoticia);  

        await _IAplicacaoNoticia.Excluir(novaNoticia);

        return novaNoticia.Notificacoes;
    }


    [Authorize]
    [Produces("application/json")]
    [HttpGet("/api/BuscarPOrId")]
    public async Task<Noticia> BuscarPorId(NoticiaModel noticia)
    {
        var novaNoticia = await _IAplicacaoNoticia.BuscarPorId(noticia.IdNoticia);

        return novaNoticia;
    }

}