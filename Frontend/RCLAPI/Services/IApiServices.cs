using RCLAPI.DTO;

namespace RCLAPI.Services;

public interface IApiServices
{
    public Task<(List<ProdutoDTO>? Produtos, string? ErrorMessage)> GetProdutos(string tipoProduto, string categoriaId);
    public Task<ProdutoDTO> GetDetalheProduto(int IdProduto);
    public Task<List<ProdutoDTO>> GetProdutosEspecificos(string produtoTipo, int? IdCategoria);
    public Task<(T? Data, string? ErrorMessage)> GetAsync<T>(string endpoint);
    public Task<List<Categoria>> GetCategorias();
    public Task<(bool Data, string? ErrorMessage)> ActualizaFavorito(string acao, int produtoId);
    public Task<List<ProdutoFavorito>> GetFavoritos(string utilizadorId);

    // Novos métodos para o carrinho
    Task<(List<ItemCarrinhoCompra>? Items, string? ErrorMessage)> GetCarrinho();
    Task<(bool Success, string? ErrorMessage)> AdicionarItemCarrinho(ItemCarrinhoCompra item);
    Task<(bool Success, string? ErrorMessage)> RemoverItemCarrinho(int produtoId);
    Task<(bool Success, string? ErrorMessage)> AtualizarQuantidadeCarrinho(int produtoId, int quantidade);
    Task<(bool Success, string? ErrorMessage)> MigrarCarrinhoLocal(List<ItemCarrinhoCompra> items);
    Task<(bool Success, string? ErrorMessage)> LimparCarrinho();

    // Novos métodos para a encomenda
    Task<ApiResponse<int>> CriarPedido(CheckoutDTO checkoutDto);
    Task<ApiResponse<List<PedidoDTO>>> GetMeusPedidos();
    Task<ApiResponse<PedidoDTO>> GetPedido(int pedidoId);


}
