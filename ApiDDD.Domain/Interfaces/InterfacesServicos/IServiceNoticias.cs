using ApiDDD.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Domain.Interfaces.InterfacesServicos;
public interface IServiceNoticias
{
    Task AdicionaNoticia(Noticia noticia);
    Task AtualizaNoticia(Noticia noticia);
    Task<List<Noticia>> ListarNoticiasAtivas();
}
