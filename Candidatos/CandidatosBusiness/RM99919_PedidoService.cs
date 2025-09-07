using CandidatosData;
using CpModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CpBusiness
{
    public class RM99919_PedidoService(ApplicationDbContext context) : IRM99919_PedidoService
    {

        public List<RM99919_PedidoModel> ListarTodos()
        {
            // Sua lógica para buscar os pedidos
            return new List<RM99919_PedidoModel>();
        }
    }
}
