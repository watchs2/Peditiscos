using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories
{
    public interface ICarrinhoRepository
    {
        Task<IEnumerable<CarrinhoItem>> GetCarrinhoByUserId(string userId);
        Task<CarrinhoItem> GetCarrinhoItem(string userId, int produtoId);
        Task<CarrinhoItem> AddItem(CarrinhoItem item);
        Task<bool> UpdateQuantidade(string userId, int produtoId, int quantidade);
        Task<bool> RemoveItem(string userId, int produtoId);
        Task<bool> ClearCarrinho(string userId);
    }
}
