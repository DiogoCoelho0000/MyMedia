using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.Shared.Data.DTO.ItemEncomendaDTO
{
    public class ItemEncomendaDTO
    {
        public int Id { get; set; }

        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; }

        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal TotalLinha => Quantidade * PrecoUnitario;
    }
}
