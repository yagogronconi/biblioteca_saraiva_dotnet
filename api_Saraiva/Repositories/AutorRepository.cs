using BibliotecaApi.Data;
using BibliotecaApi.Models;
using BibliotecaApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Repositories;

public class AutorRepository : IAutorRepository
{
    private readonly BibliotecaContext _context;
    public AutorRepository(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<List<Autor>> ListarTodosAsync()
    {
        return await _context.Autores
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<Autor?> BuscarPorIdAsync(int id)
    {
        return await _context.Autores
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Autor> AdicionarAsync(Autor autor)
    {
        _context.Autores.Add(autor);
        await _context.SaveChangesAsync();
        return autor;
    }

    public async Task<Autor> AtualizarAsync(Autor autor)
    {
        _context.Autores.Update(autor);
        await _context.SaveChangesAsync();
        return autor;
    }

    public async Task RemoverAsync(Autor autor)
    {
        _context.Autores.Remove(autor);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> PossuiLivrosAsync(int autorId)
    {
        return await _context.Livros.AnyAsync(l => l.AutorId ==autorId);
    }
}