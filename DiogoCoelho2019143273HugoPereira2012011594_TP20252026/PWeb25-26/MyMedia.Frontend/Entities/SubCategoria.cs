using System.ComponentModel.DataAnnotations;

namespace MyMedia.Frontend.Entities
{
    public class SubCategoria
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

       
        [Required]
        public int CategoriaId { get; set; }

        public Categoria Categoria { get; set; } = null!;

        
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}
