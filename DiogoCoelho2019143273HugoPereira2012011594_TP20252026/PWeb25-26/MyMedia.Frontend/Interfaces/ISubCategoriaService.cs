//using MyMedia.Frontend.Components.Pages.CategoriasPages.SubCategoriasPages;
using MyMedia.Shared.Data.DTO.CategoriaDTO.SubCategoria;

namespace MyMedia.Frontend.Interfaces
{
    public interface ISubCategoriaService
    {
        Task<List<SubCategoriaDTO>> GetAll();
        Task<List<SubCategoriaDTO>> GetByCategoria(int categoriaId, string token);
        Task<SubCategoriaDTO> GetSubCategoriaByID(int subCategoriaId, string token);
        Task<HttpResponseMessage>  Update(int subCategoriaId, SubCategoriaDTO dto, string token);
        Task<HttpResponseMessage> Create(SubCategoriaCreateDTO dto);
        Task Delete(int id);
    }
}
