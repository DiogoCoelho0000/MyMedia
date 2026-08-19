using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.UtilizadorDTO
{
    public class UserDTO
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public bool Ativo { get; set; }
        public string? Nome { get; set; }
        public string? Apelido { get; set; }
        public long? NIF { get; set; }
        public string? Rua { get; set; }
        public string? Localidade1 { get; set; }
        public string? Localidade2 { get; set; }
        public string? Pais { get; set; }
        public string CodigoPostal { get; set; } = string.Empty;
        public byte[]? Fotografia { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
