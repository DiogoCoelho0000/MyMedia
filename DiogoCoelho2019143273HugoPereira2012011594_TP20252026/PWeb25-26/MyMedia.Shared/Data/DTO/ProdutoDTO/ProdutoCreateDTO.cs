using MyMedia.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.ProdutoDTO
{
    public class ProdutoCreateDTO
    {
        [Required]
        [MaxLength(200)]
        public string Nome { get; set; }

        public string? Descricao { get; set; }

        //Preços
        [Range(0.01, double.MaxValue)]
        public decimal PrecoBase { get; set; }

        //Stock
        public int Stock { get; set; }

        //Relações com outras tabelas
        [Required]
        public int CategoriaId { get; set; }
        public int? SubCategoriaId { get; set; }
        public string? CategoriaNome { get; set; }

        public bool Ativo { get; set; } = false;

        //Estado do produto
        public EstadoProduto Estado { get; set; }
        //Imagem do produto
        public byte[]? Imagem { get; set; }


    }
}
