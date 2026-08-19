using MyMedia.Shared.Data.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyMedia.API.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nome { get; set; }
        [Required]
        public int? Ordem { get; set; }
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; } //no create é preciso converter
        [NotMapped] // nao mapeia a linha de baixo
        public IFormFile? ImageFile { get; set; }
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
        public ICollection<SubCategoria> SubCategorias { get; set; } = new List<SubCategoria>();
    }
}
