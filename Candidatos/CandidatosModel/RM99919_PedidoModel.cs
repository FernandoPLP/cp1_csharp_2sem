using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CpModel
{
    public class RM99919_PedidoModel
    {
        [Key] public int idPedido { get; set; }
        public required DateTime dataPedido { get; set; }

        [Column(TypeName = "NUMBER(18,2)")]
        public decimal valorTotal { get; set; }
    }
}
