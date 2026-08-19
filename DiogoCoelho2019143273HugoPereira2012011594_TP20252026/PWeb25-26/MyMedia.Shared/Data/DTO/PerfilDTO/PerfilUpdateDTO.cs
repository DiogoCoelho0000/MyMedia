using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.PerfilDTO
{
    public class PerfilUpdateDTO
    {
        [Required]
        public string Email { get; set; }
        public string? Nome { get; set; }
        public string? Apelido { get; set; }
        public long? NIF { get; set; }
        public string? Rua { get; set; }
        public string? Localidade1 { get; set; }
        public string? Localidade2 { get; set; }
        public string? Pais { get; set; }
        public string CodigoPostal { get; set; } = string.Empty;

    }
}
