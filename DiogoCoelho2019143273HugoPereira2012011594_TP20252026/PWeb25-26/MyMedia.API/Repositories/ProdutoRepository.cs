using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.API.Repositories.Interfaces;


namespace MyMedia.API.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Produto?> GetWithItensEncomendaById(int id)
        {
            return await _context.Produtos
                .Include(p => p.ItensEncomenda)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<List<Produto>> GetAll()
        {
            return await _context.Produtos
                .Include(p => p.Categoria)
                .Include(p => p.SubCategoria)
                .Include(p => p.Fornecedor)
                .ToListAsync();
        }

        public async Task<Produto?> GetById(int id)
        {
            return await _context.Produtos.Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<IEnumerable<Produto>> GetByCategoria(int categoriaId)
        {
            return await _context.Produtos
                .Where(p => p.CategoriaId == categoriaId)
                .Include(p => p.Categoria)
                .Include(p => p.SubCategoria)
                .ToListAsync();
        }
        public async Task Add(Produto p)
        {
            _context.Produtos.Add(p);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Produto p)
        {
            _context.Produtos.Update(p);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Produto p)
        {
            _context.Produtos.Remove(p);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Produto>> GetByFornecedor(string fornecedorId)
        {
            return await _context.Produtos
                .Where(p => p.FornecedorId == fornecedorId)
                .Include(p => p.Categoria)
                .Include(p => p.SubCategoria)
                .ToListAsync();
        }

        public async Task<Produto> GetProdutoDestaquePorCategoria(int categoriaId)
        {
            var produtos = await _context.Produtos
                .Where(p => p.CategoriaId == categoriaId && p.Ativo && p.Estado == Entities.Enum.EstadoProduto.Visivel)
                .ToListAsync();

            if (!produtos.Any()) return null;

            // Produto aleatório como destaque
            var rnd = new Random();
            int index = rnd.Next(produtos.Count);
            return produtos[index];
        }
    }
}