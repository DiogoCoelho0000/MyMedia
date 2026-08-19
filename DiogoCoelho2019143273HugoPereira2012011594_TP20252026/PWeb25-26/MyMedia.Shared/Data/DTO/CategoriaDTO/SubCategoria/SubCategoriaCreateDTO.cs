using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.CategoriaDTO.SubCategoria
{
    public class SubCategoriaCreateDTO
    {
        public string Nome { get; set; } = null!;
        [Required]
        public int? Ordem { get; set; }
        public byte[]? Imagem { get; set; }
        public int CategoriaId { get; set; }
    }
}
