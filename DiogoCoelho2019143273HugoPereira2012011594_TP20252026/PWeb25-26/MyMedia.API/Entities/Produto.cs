using MyMedia.API.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using MyMedia.Shared.Data.DTO;
using MyMedia.API.Entities.Enum;

namespace MyMedia.API.Entities
{
    public class Produto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Nome { get; set; }

        public string? Descricao { get; set; }

        //Preços

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoBase { get; set; }          //Preço que é colocado inicialmente pelo fornecedor
        public decimal? PrecoFinal { get; set; }        //preço final calculado pelo administrador

        //Stock
        public int Stock { get; set; }

        //Controlo do produto
        public bool Ativo { get; set; }                 // Para o controlo Administrativo
        public EstadoProduto Estado { get; set; }       // Pendente, Visivel, inativo

        //Relações com outras tabelas
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
        public int? SubCategoriaId { get; set; }
        public SubCategoria SubCategoria { get; set; } = null!;
        public ICollection<ItemEncomenda> ItensEncomenda { get; set; } = new List<ItemEncomenda>();

        //Imagem do produto
        public byte[]? Imagem { get; set; }


        //Fornecedor
        public string? FornecedorId { get; set; }
        public ApplicationUser? Fornecedor { get; set; }

        //Data de criação
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    }
}
