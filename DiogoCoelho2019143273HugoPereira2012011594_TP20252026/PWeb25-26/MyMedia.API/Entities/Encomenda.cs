using MyMedia.API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyMedia.Shared.Data.DTO;
using MyMedia.API.Entities.Enum;

namespace MyMedia.API.Entities
{
    public class Encomenda
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public EstadoEncomenda Estado { get; set; } = EstadoEncomenda.Pendente;


        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        public ICollection<ItemEncomenda> Itens { get; set; } = new List<ItemEncomenda>();

        public string? ProcessadoPorUserId { get; set; }
        public DateTime? DataProcessamento { get; set; }
        public decimal Preco { get; internal set; }
        public int Stock { get; internal set; }

        public string Rua { get; set; } = string.Empty;
        public string Localidade1 { get; set; } = string.Empty;
        public string Localidade2 { get; set; } = string.Empty;
        public string CodigoPostal {  get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string MetodoPagamento { get; set; }
    }
}
