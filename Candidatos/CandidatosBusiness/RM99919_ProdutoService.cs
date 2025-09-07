using CandidatosData;
using CpModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CpBusiness
{
    public class RM99919_ProdutoService(ApplicationDbContext context) : IRM99919_ProdutoService
    {
        public List<RM99919_ProdutoModel> ListarTodos()
        {
            // Sua lógica para buscar os pedidos
            return new List<RM99919_ProdutoModel>();
        }
    }
}
