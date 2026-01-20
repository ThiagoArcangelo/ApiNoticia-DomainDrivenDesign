using ApiDDD.Domain.Interfaces.Generics;
using ApiDDD.Infrastructure.Configuracoes;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

namespace ApiDDD.Infrastructure.Repositories.Generics;

public class RepositorieGeneric<T> : IGenerics<T>, IDisposable where T : class
{
    // Injeção de dependência - Infrastructure Configurações Context
    private readonly DbContextOptions<Context> _OptionsBuilder;

    public RepositorieGeneric()
    {
        _OptionsBuilder = new DbContextOptions<Context>();
    }

    public async Task Adicionar(T Objeto)
    {
        using (var data = new Context(_OptionsBuilder))
        {
            await data.Set<T>().AddAsync(Objeto);
            await data.SaveChangesAsync();
        }
    }

    public async Task Atualizar(T Objeto)
    {
        using var data = new Context(_OptionsBuilder);

        data.Set<T>().Update(Objeto);
        await data.SaveChangesAsync();
    }

    public async Task<T?> BuscarPorId(int? id)
    {
        using var data = new Context(_OptionsBuilder);

        return await data.Set<T>().FindAsync(id);
    }

    public async Task Excluir(T Objeto)
    {
        using var data = new Context(_OptionsBuilder);

        data.Set<T>().Remove(Objeto);
        await data.SaveChangesAsync();
    }

    public async Task<List<T>> Listar()
    {
        using var data = new Context(_OptionsBuilder);

        // AsNoTracking melhora a performance da consulta, pois não rastreia as entidades retornadas 
        return await data.Set<T>().AsNoTracking().ToListAsync();
    }

    private bool disposed = false;

    private SafeHandle handle = new SafeFileHandle(IntPtr.Zero, true);

    #region Implementação do Dispose

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
            return;

        if (disposing)
        {
            handle.Dispose();
        }

        disposed = true;
    }

    public Task<T> BuscarPorId(int id)
    {
        throw new NotImplementedException();
    }

    #endregion Implementação do Dispose
}