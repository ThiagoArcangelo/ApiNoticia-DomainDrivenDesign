using ApiDDD.Application.Interfaces.Generics;
using ApiDDD.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Application.Interfaces;
public interface IAplicacaoNoticia : IAplicacaoGenerica<Noticia>
{
    Task AdicionaNoticia(Noticia noticia);
    Task AtualizaNoticia(Noticia noticia);
    Task<List<Noticia>> ListarNoticiasAtivas();
}
