using ApiDDD.Domain.Interfaces;
using ApiDDD.Entities.Entities;
using ApiDDD.Infrastructure.Configuracoes;
using ApiDDD.Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Infrastructure.Repositories;
public class RepositorioNoticia : RepositorieGeneric<Noticia>, INoticia
{
    private readonly DbContextOptions<Context> _optionsBuilder;

    public RepositorioNoticia()
    {
        _optionsBuilder = new DbContextOptions<Context>();
    }

    public async Task<List<Noticia>> ListarNoticias(Expression<Func<Noticia, bool>> exNoticia)
    {
        using var banco = new Context(_optionsBuilder);

        return await banco.Noticia.Where(exNoticia).AsNoTracking().ToListAsync();
        
    }
}
