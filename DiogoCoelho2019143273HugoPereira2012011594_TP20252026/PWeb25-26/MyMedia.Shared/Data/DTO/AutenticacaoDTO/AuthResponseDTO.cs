using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.AutenticacaoDTO
{
    public class AuthResponseDTO
    {
        public bool Success { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Message { get; set; }
        public DateTime ExpiraEm { get; set; }
        public List<string> Role { get; set; } = new();
    }
}
