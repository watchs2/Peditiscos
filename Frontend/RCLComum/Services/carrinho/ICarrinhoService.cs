using RCLAPI.DTO;
using RCLAPI.Services;

namespace RCLComum.Services.Carrinho
{
    public interface ICarrinhoService
    {
        Task<ApiResponse<bool>> AdicionarItem(ItemCarrinhoCompra item);
        Task<ApiResponse<List<ItemCarrinhoCompra>>> ObterCarrinho();
        Task<ApiResponse<bool>> RemoverItem(int itemId);
        Task<ApiResponse<bool>> AtualizarQuantidade(int itemId, int quantidade);

        Task<ApiResponse<bool>> LimparCarrinho();
        Task<ApiResponse<bool>> MigrarCarrinhoLocalParaServidor();
    }
}