using MyMedia.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.ProdutoDTO
{
    public class ProdutoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Descricao { get; set; }

        //Preços
        public decimal PrecoBase { get; set; }          //preço que é colocado inicialmente pelo fornecedor
        public decimal? PrecoFinal { get; set; }        //preço final calculado pelo administrador

        //Stock
        public int Stock { get; set; }

        //Controlo do produto
        public bool Ativo { get; set; }                 // Para o controlo Administrativo
        public EstadoProduto Estado { get; set; }       // Pendente, Visivel, inativo

        //Relações com outras tabelas
        public int? SubCategoriaId { get; set; }
        public string? SubCategoriaNome { get; set; }
        public int CategoriaId { get; set; }
        public string? CategoriaNome { get; set; }

        //Fornecedor
        public string? FornecedorId { get; set; }
        public string? FornecedorNome { get; set; }

        //Data de criação
        public DateTime DataCriacao { get; set; }

        //Imagem do produto
        public byte[]? Imagem { get; set; }
    }
}
