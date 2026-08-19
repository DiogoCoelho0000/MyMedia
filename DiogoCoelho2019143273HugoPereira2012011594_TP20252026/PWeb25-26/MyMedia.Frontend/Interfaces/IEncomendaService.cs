using MyMedia.Shared.Data.DTO.EncomendaDTO;

namespace MyMedia.Frontend.Interfaces
{
    public interface IEncomendaService
    {
        Task<List<EncomendaDTO>> GetAll();
        Task<EncomendaDTO?> GetById(int id);
        Task<bool> AtualizarEstado(int id, string novoEstado);
    }
}
