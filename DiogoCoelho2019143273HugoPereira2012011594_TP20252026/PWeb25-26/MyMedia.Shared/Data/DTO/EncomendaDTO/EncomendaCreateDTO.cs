using MyMedia.Shared.Data.DTO.ItemEncomendaDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.EncomendaDTO
{
    public class EncomendaCreateDTO
    {
        //[Required]
        //public string UserId { get; set; }
        public string Rua { get; set; }
        public string Localidade1 { get; set; }
        public string Localidade2 { get; set; }
        public string CodigoPostal { get; set; } = string.Empty;
        public string Pais { get; set; }
        public string MetodoPagamento { get; set; }
        [Required]
        public List<ItemEncomendaCreateDTO> Itens { get; set; }
    }


}
