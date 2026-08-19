using MyMedia.API.Entities;

namespace MyMedia.API.Repositories.Interfaces
{
    public interface IEncomendaRepository
    {
        Task<List<Encomenda>> GetAll();
        Task<Encomenda?> GetById(int id);
        Task Add(Encomenda e);
        Task Update(Encomenda e);
    }
}
