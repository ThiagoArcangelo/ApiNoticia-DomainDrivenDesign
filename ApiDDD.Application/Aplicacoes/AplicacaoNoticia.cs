using ApiDDD.Application.Interfaces;
using ApiDDD.Domain.Interfaces;
using ApiDDD.Domain.Interfaces.InterfacesServicos;
using ApiDDD.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Application.Aplicacoes;
public class AplicacaoNoticia : IAplicacaoNoticia
{
    INoticia _INoticia;
    IServiceNoticias _IServicoNoticia;

    public AplicacaoNoticia(INoticia iNoticia, IServiceNoticias iServicoNoticia)
    {
        _INoticia = iNoticia;
        _IServicoNoticia = iServicoNoticia;
    }

    public async Task<List<Noticia>> ListarNoticiasAtivas()
    {
        return await _IServicoNoticia.ListarNoticiasAtivas();
    }

    public async Task AtualizaNoticia(Noticia noticia)
    {
        await _IServicoNoticia.AtualizaNoticia(noticia);
    }


    public async Task AdicionaNoticia(Noticia noticia)
    {
        await _IServicoNoticia.AdicionaNoticia(noticia);
    }

    public async Task Adicionar(Noticia Objeto)
    {
        await _INoticia.Adicionar(Objeto);
    }

    public async Task Atualizar(Noticia Objeto)
    {
        await _INoticia.Atualizar(Objeto);
    }

    public async Task<Noticia> BuscarPorId(int Id)
    {
        return await _INoticia.BuscarPorId(Id);
    }

    public async Task Excluir(Noticia Objeto)
    {
        await _INoticia.Excluir(Objeto);
    }

    public async Task<List<Noticia>> Listar()
    {
        return await _INoticia.Listar();
    }
}
