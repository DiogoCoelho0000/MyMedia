using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.API.Repositories.Interfaces;

namespace MyMedia.API.Repositories
{
    public class EncomendaRepository : IEncomendaRepository
    {
        private readonly ApplicationDbContext _context;

        public EncomendaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Encomenda>> GetAll()
        {
            return await _context.Encomendas
                .Include(e => e.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(e => e.User)
                .ToListAsync();
        }

        public async Task<Encomenda?> GetById(int id)
        {
            return await _context.Encomendas
                .Include(e => e.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task Add(Encomenda e)
        {
            _context.Encomendas.Add(e);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Encomenda e)
        {
            _context.Encomendas.Update(e);
            await _context.SaveChangesAsync();
        }
    }
}
