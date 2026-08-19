using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMedia.API.Entities
{
    public class ItemEncomenda
    {
        public int Id { get; set; }


        public int EncomendaId { get; set; }
        public Encomenda Encomenda { get; set; }


        public int ProdutoId { get; set; }
        public Produto Produto { get; set; }

        public int Quantidade { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoUnitario { get; set; }

        [NotMapped]
        public decimal TotalLinha => Quantidade * PrecoUnitario;
    }
}
