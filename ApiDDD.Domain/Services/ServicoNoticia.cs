using ApiDDD.Domain.Interfaces;
using ApiDDD.Domain.Interfaces.InterfacesServicos;
using ApiDDD.Entities.Entities;

namespace ApiDDD.Domain.Services;

public class ServicoNoticia : IServiceNoticias
{
    private readonly INoticia _INoticia;

    public ServicoNoticia(INoticia noticia)
    {
        _INoticia = noticia;
    }

    public async Task AdicionaNoticia(Noticia noticia)
    {
        var validarTitulo = noticia.ValidarPropriedadeString(noticia.Titulo, "Titulo");
        var validarInformacao = noticia.ValidarPropriedadeString(noticia.Informacao, "Informacao");

        if (validarTitulo && validarInformacao)
        {
            noticia.DataAlteracao = DateTime.Now;
            noticia.DataCadastro = DateTime.Now;
            noticia.Ativo = true;
            await _INoticia.Adicionar(noticia);
        }
    }

    public async Task AtualizaNoticia(Noticia noticia)
    {
        var validarTitulo = noticia.ValidarPropriedadeString(noticia.Titulo, "Titulo");
        var validarInformacao = noticia.ValidarPropriedadeString(noticia.Informacao, "Informacao");

        if (validarTitulo && validarInformacao)
        {
            noticia.DataAlteracao = DateTime.Now;
            noticia.DataCadastro = DateTime.Now;
            noticia.Ativo = true;
            await _INoticia.Atualizar(noticia);
        }
    }

    public async Task<List<Noticia>> ListarNoticiasAtivas()
    {
        return await _INoticia.ListarNoticias(n => n.Ativo); 
    }
}