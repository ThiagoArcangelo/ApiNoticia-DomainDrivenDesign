using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Domain.Interfaces.Generics;

public interface IGenerics<T> where T : class
{
    Task Adicionar(T Objeto);
    Task Atualizar(T Objeto);
    Task Excluir(T Objeto);
    Task<T> BuscarPorId(int id);
    Task<List<T>> Listar();
}