using MyMedia.API.Entities;

namespace MyMedia.API.Repositories.Interfaces
{
    public interface ISubCategoriaRepository
    {
        Task<List<SubCategoria>> GetAll();
        Task<List<SubCategoria>> GetByCategoria(int categoriaId);
        Task<SubCategoria?> GetById(int id);
        Task Add(SubCategoria subCategoria);
        Task Update(SubCategoria subCategoria);
        Task<bool> OrdemExisteAsync(int categoriaId, int ordem, int? ignorarId = null);
        Task Delete(SubCategoria subCategoria);
    }
}
