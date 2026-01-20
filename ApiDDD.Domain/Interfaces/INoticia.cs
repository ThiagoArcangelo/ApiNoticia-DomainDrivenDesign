using ApiDDD.Domain.Interfaces.Generics;
using ApiDDD.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Domain.Interfaces;

public interface INoticia : IGenerics<Noticia>
{
    Task<List<Noticia>> ListarNoticias(Expression<Func<Noticia, bool>> exNoticia);
}