using MyMedia.Shared.Data.DTO.ProdutoDTO;

using System.Net;
using System.Net.Http.Headers;
using static System.Net.WebRequestMethods;

namespace MyMedia.Frontend.Interfaces
{
    public interface IProdutoService
    {
        Task<List<ProdutoDTO>> GetAll();
        Task<List<ProdutoDTO>> GetByFornecedor(string token);
        Task<ProdutoDTO?> GetById(int id);
        Task<List<ProdutoDTO>> GetByCategoria(int categoriaId);
        Task<bool> Create(ProdutoCreateDTO dto, string token);
        Task<bool> CreateFornecedor(ProdutoCreateDTO dto, string token);
        Task<bool> ToggleAtivo(int id, string token);
        Task<bool> Update(int id, ProdutoCreateDTO dto, string token);
        Task<HttpResponseMessage> Delete(int id, string token);
        public Task<bool> Aprovar(int id, AprovarProdutoDTO dto, string token);
        public Task TornarInvisivel(int id, string token);

        public Task<ProdutoDTO?> GetProdutoDestaque(int categoriaId);


    }
}
