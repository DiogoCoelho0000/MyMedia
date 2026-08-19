using MyMedia.Shared.Data.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.EncomendaDTO
{
    public class EncomendaEstadoDTO
    {
        [Required]
        public EstadoEncomenda NovoEstado { get; set; }
    }
}
