using MyMedia.Shared.Data.DTO.ItemEncomendaDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.EncomendaDTO
{
    public class EncomendaAdminDTO
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public string Estado { get; set; } = "";
        public string EmailCliente { get; set; } = "";
        public decimal Total { get; set; }
        public string UserId { get; set; }
        public string? ProcessadoPorUserId { get; set; }
        public string Rua { get; set; } = string.Empty;
        public string Localidade1 { get; set; } = string.Empty;
        public string Localidade2 { get; set; } = string.Empty;
        public string CodigoPostal { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string MetodoPagamento { get; set; }

        public List<ItemEncomendaAdminDTO> Itens { get; set; } = new();
    }
}
