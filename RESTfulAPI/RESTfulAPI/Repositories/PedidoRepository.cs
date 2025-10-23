using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Context;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido> CriarPedido(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }

        public async Task<Pedido> ObterPedido(int id)
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pedido>> ObterPedidosUsuario(string userId)
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }
    }
}