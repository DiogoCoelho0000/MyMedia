using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.CategoriaDTO.SubCategoria
{
    public class SubCategoriaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public int? Ordem { get; set; }
        public byte[]? Imagem { get; set; }
        public int CategoriaId { get; set; }
    }
}
