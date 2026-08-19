using AutoMapper;
using MyMedia.API.Entities;
using MyMedia.Shared.Data.DTO.CategoriaDTO;
using MyMedia.Shared.Data.DTO.EncomendaDTO;
using MyMedia.Shared.Data.DTO.ItemEncomendaDTO;
using MyMedia.Shared.Data.DTO.ProdutoDTO;
using MyMedia.Shared.Data.DTO.UtilizadorDTO;

namespace MyMedia.API.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Produto
            CreateMap<Produto, ProdutoDTO>()
                .ForMember(dest => dest.CategoriaNome,
                    opt => opt.MapFrom(src => src.Categoria.Nome))
            .ForMember(dest => dest.SubCategoriaNome,
                opt => opt.MapFrom(src => src.SubCategoria != null
                    ? src.SubCategoria.Nome
                    : null));

            CreateMap<ProdutoCreateDTO, Produto>();

            // Categoria
            CreateMap<Categoria, CategoriaDTO>()
                .ForMember(dest => dest.TotalProdutos,
                    opt => opt.MapFrom(src => src.Produtos.Count));

            CreateMap<CategoriaCreateDTO, Categoria>();

            // Encomenda
            //CreateMap<Encomenda, EncomendaDTO>()
            //    .ForMember(dest => dest.Username,
            //        opt => opt.MapFrom(src => src.User.UserName));
            CreateMap<Encomenda, EncomendaDTO>()
                .ForMember(d => d.Username,
                    o => o.MapFrom(s => s.User.UserName))
                .ForMember(d => d.Estado,
                    o => o.MapFrom(s => s.Estado.ToString()));

            CreateMap<ItemEncomenda, ItemEncomendaDTO>();

            // User
            CreateMap<ApplicationUser, UserDTO>();
        }
    }
}
