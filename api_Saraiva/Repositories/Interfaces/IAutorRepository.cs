using BibliotecaApi.Models;

namespace BibliotecaApi.Repositories.Interfaces;

public interface IAutorRepository
{
    Task<List<Autor>> ListarTodosAsync();
    Task<Autor?> BuscarPorIdAsync(int id);
    Task<Autor> AdicionarAsync(Autor autor);
    Task<Autor> AtualizarAsync(Autor autor);
    Task RemoverAsync(Autor autor);
    Task<bool> PossuiLivrosAsync(int autorId);
}