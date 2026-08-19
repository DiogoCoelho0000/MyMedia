using MyMedia.Shared.Data.DTO.EncomendaDTO;
using System.Net.Http.Headers;
using static System.Net.WebRequestMethods;

namespace MyMedia.Frontend.Interfaces
{
    public interface IEncomendaAdminService
    {
        void AddToken(string token);

        Task<List<EncomendaAdminDTO>> GetAll(string token);

        Task Confirmar(int id, string token);

        Task Rejeitar(int id, string token);

        Task Expedir(int id, string token);
    }
}
