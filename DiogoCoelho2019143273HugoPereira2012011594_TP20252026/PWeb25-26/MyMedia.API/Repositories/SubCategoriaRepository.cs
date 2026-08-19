using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.API.Repositories.Interfaces;

namespace MyMedia.API.Repositories
{
    public class SubCategoriaRepository : ISubCategoriaRepository
    {
        private readonly ApplicationDbContext _context;

        public SubCategoriaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SubCategoria>> GetAll()
        {
            return await _context.SubCategorias
                .Include(s => s.Categoria)
                .ToListAsync();
        }

        public async Task<List<SubCategoria>> GetByCategoria(int categoriaId)
        {
            return await _context.SubCategorias
                .Where(s => s.CategoriaId == categoriaId)
                .ToListAsync();
        }

        public async Task<SubCategoria?> GetById(int id)
        {
            return await _context.SubCategorias.FindAsync(id);
        }

        public async Task Add(SubCategoria subCategoria)
        {
            _context.SubCategorias.Add(subCategoria);
            await _context.SaveChangesAsync();
        }

        public async Task Update(SubCategoria subCategoria)
        {
            _context.SubCategorias.Update(subCategoria);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> OrdemExisteAsync(int categoriaId, int ordem, int? ignorarId = null)
        {
            return await _context.SubCategorias.AnyAsync(s =>
                s.CategoriaId == categoriaId &&
                s.Ordem == ordem &&
                (!ignorarId.HasValue || s.Id != ignorarId.Value)
            );
        }
        public async Task Delete(SubCategoria subCategoria)
        {
            _context.SubCategorias.Remove(subCategoria);
            await _context.SaveChangesAsync();
        }
    }
}
