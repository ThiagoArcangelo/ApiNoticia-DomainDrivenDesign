using ApiDDD.Domain.Interfaces;
using ApiDDD.Entities.Entities;
using ApiDDD.Entities.Enums;
using ApiDDD.Infrastructure.Configuracoes;
using ApiDDD.Infrastructure.Repositories.Generics;
using Microsoft.EntityFrameworkCore;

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
                Celular = celular,
                Tipo = TipoUsuario.Comum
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

    public async Task<bool> ExisteUsuario(string email, string senha)
    {
        try
        {
            using (var data = new Context(_optionsBuilder))
            {
                return await data.ApplicationUsers.
                    Where(u => u.Email == email && u.PasswordHash == senha)
                    .AsNoTracking()
                    .AnyAsync();
            }
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<string> RetornaIdUsuario(string email)
    {
        try
        {
            using (var data = new Context(_optionsBuilder))
            {
                var usuario = await data.ApplicationUsers.
                    Where(u => u.Email.Equals(email))
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                return usuario.Id;
            }
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}