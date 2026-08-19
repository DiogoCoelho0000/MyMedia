using MyMedia.API.Entities;

namespace MyMedia.API.Repositories.Interfaces
{
    public interface IProdutoRepository
    {
        Task<List<Produto>> GetAll();
        Task<Produto?> GetById(int id);
        Task<IEnumerable<Produto>> GetByCategoria(int categoriaId);
        Task Add(Produto p);
        Task Update(Produto p);
        Task Delete(Produto p);

        Task<Produto> GetWithItensEncomendaById(int id);

        Task<List<Produto>> GetByFornecedor(string fornecedorId);
        Task<Produto> GetProdutoDestaquePorCategoria(int categoriaId);
    }
}
