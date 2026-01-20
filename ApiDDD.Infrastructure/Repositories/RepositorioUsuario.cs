using ApiDDD.Domain.Interfaces;
using ApiDDD.Entities.Entities;
using ApiDDD.Infrastructure.Configuracoes;
using ApiDDD.Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Infrastructure.Repositories;
public class RepositorioUsuario : RepositorieGeneric<ApplicationUser>, IUsuario
{
    private readonly DbContextOptions<Context> _optionsBuilder;

    public RepositorioUsuario()
    {
        _optionsBuilder = new DbContextOptions<Context>();
    }

    public async Task<bool> AdicionarUsuario(string email, string senha, int idade, string celular)
    {
        try
        {
            bool retorno = false;

            using var data = new Context(_optionsBuilder);
            await data.ApplicationUsers.AddAsync(new ApplicationUser
            {
                Email = email,
                PasswordHash = senha,
                Idade = idade,
                Celular = celular
            });

            if (await data.SaveChangesAsync() > 0)
                retorno = true;

            return retorno;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }        

    }
}
