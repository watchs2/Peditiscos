using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public interface IPedidoRepository
    {
        Task<Pedido> CriarPedido(Pedido pedido);
        Task<Pedido> ObterPedido(int id);
        Task<IEnumerable<Pedido>> ObterPedidosUsuario(string userId);
    }
}