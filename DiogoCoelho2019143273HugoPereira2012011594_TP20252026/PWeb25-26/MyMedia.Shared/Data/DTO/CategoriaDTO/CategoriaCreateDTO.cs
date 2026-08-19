using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.CategoriaDTO
{
    public class CategoriaCreateDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome da categoria é obrigatorio")]
        public string? Nome { get; set; }
        [Required]
        public int? Ordem { get; set; }
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; } //no create é preciso converter

        //[NotMapped] // nao mapeia a linha de baixo
        //public IFormFile? ImageFile { get; set; }
    }
}
