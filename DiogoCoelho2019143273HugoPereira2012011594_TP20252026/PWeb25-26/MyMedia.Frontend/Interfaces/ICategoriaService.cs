using MyMedia.Shared.Data.DTO.CategoriaDTO;

namespace MyMedia.Frontend.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<CategoriaDTO>> GetAll();
        Task<CategoriaDTO?> GetById(int id, string token);
        Task<bool> CreateCategoria(CategoriaCreateDTO dto, string token);
        Task<bool> UpdateCategoria(int id, CategoriaCreateDTO dto, string token);
        Task<bool> DeleteCategoria(int id, string token);
    }
}
