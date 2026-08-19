using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyMedia.Shared.Data.DTO.EncomendaDTO
{
    public class EncomendaDTO
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public string Estado { get; set; } = "";
        public string? Username { get; set; }
        public string UserId { get; set; }


        public string Rua { get; set; } = string.Empty;
        public string Localidade1 { get; set; } = string.Empty;
        public string Localidade2 { get; set; } = string.Empty;
        public string CodigoPostal { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string MetodoPagamento { get; set; }
        public decimal Total { get; set; }


        public List<ItemEncomendaDTO.ItemEncomendaDTO> Itens { get; set; } = new();
    }
}
