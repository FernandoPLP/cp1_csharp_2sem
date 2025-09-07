using CpModel;
using Microsoft.EntityFrameworkCore;

namespace CandidatosData
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<RM99919_FornecedorModel> Fornecedores { get; set; }

        public DbSet<RM99919_ProdutoModel> Produtos { get; set; }

        public DbSet<RM99919_PedidoModel> Pedidos { get; set; }
    }
}