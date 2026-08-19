using MyMedia.API.Entities;

namespace MyMedia.API.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> GetAll();
        Task<Categoria?> GetById(int id);
        Task Add(Categoria c);
        Task Update(Categoria c);
        Task Delete(Categoria c);
    }
}
