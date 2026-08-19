using MyMedia.API.Entities;
using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Repositories.Interfaces;

namespace MyMedia.API.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAll()
        {
            return await _context.Categorias.Include(c => c.Produtos).ToListAsync();
        }

        public async Task<Categoria?> GetById(int id)
        {
            return await _context.Categorias.Include(c => c.Produtos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task Add(Categoria c)
        {
            _context.Categorias.Add(c);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Categoria c)
        {
            _context.Categorias.Update(c);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Categoria c)
        {
            _context.Categorias.Remove(c);
            await _context.SaveChangesAsync();
        }
    }
}
