using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MyMedia.Frontend.Entities
{
    
    public class Produto
    {
        public int Id { get; set; }
        [StringLength(100)]
        [Required]
        public string? Nome { get; set; }
        [StringLength(200)]
        [Required]
        public string? Detalhe { get; set; }
        [StringLength(200)]
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }
        public bool Promocao { get; set; }
        public bool MaisVendido { get; set; }
        public decimal EmStock { get; set; }
        public bool Disponivel { get; set; }
        public string? Origem { get; set; }
        public int CategoriaId { get; set; } //FK de Categoria

        public Categoria Categoria { get; set; }
        public string? CategoriaNome { get; set; }
        public int? SubCategoriaId { get; set; }
        public SubCategoria SubCategoria { get; set; } = null!;
        [JsonIgnore]
        public int? ModoEntregaId { get; set; }
        public ModoEntrega modoentrega { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

    }
}
