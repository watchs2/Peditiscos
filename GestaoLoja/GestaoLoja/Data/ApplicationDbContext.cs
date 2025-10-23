
namespace GestaoLoja.Data
{
    using GestaoLoja.Entities;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
  


    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : IdentityDbContext<ApplicationUser>(options)
        {
            public DbSet<Categoria> Categorias { get; set; }
            public DbSet<Produto> Produtos { get; set; }
            public DbSet<ModoEntrega> ModosEntrega { get; set; }
             public DbSet<Pedido> Pedidos { get; set; }
             public DbSet<PedidoItem> PedidoItems { get; set; }


    }


}
