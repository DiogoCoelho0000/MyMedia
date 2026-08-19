using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.CategoriaDTO
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int? Ordem { get; set; }
        public string? UrlImagem { get; set; }
        public byte[]? Imagem { get; set; }
        //public IFormFile? ImageFile { get; set; }
        public int TotalProdutos { get; set; }

    }
}
