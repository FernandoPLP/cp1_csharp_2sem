using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CpModel
{
    public class RM99919_ProdutoModel
    {
        [Key] public int idProduto { get; set; }
        public required string nmProduto { get; set; }
        [Column(TypeName = "NUMBER(18,2)")]
        public decimal preco { get; set; }
    }
}