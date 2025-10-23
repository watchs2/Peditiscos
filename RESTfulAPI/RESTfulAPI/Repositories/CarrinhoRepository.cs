using Microsoft.EntityFrameworkCore;

using RESTfulAPI.Context;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;


public class CarrinhoRepository : ICarrinhoRepository
{
    private readonly AppDbContext _context;

    public CarrinhoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CarrinhoItem>> GetCarrinhoByUserId(string userId)
    {
        return await _context.CarrinhoItems
            .Where(c => c.UserId == userId)
            .Include(c => c.Produto)
            .ToListAsync();
    }

    public async Task<CarrinhoItem> GetCarrinhoItem(string userId, int produtoId)
    {
        return await _context.CarrinhoItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProdutoId == produtoId);
    }

    public async Task<CarrinhoItem> AddItem(CarrinhoItem item)
    {
        var existingItem = await GetCarrinhoItem(item.UserId, item.ProdutoId);

        if (existingItem != null)
        {
            existingItem.Quantidade += item.Quantidade;
            existingItem.ValorTotal = existingItem.Quantidade * existingItem.PrecoUnitario;
            _context.CarrinhoItems.Update(existingItem);
        }
        else
        {
            item.DataAdicionado = DateTime.UtcNow;
            await _context.CarrinhoItems.AddAsync(item);
        }

        await _context.SaveChangesAsync();
        return existingItem ?? item;
    }

    public async Task<bool> UpdateQuantidade(string userId, int produtoId, int quantidade)
    {
        var item = await GetCarrinhoItem(userId, produtoId);
        if (item == null) return false;

        item.Quantidade = quantidade;
        item.ValorTotal = quantidade * item.PrecoUnitario;

        _context.CarrinhoItems.Update(item);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveItem(string userId, int produtoId)
    {
        var item = await GetCarrinhoItem(userId, produtoId);
        if (item == null) return false;

        _context.CarrinhoItems.Remove(item);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> ClearCarrinho(string userId)
    {
        var items = await _context.CarrinhoItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        _context.CarrinhoItems.RemoveRange(items);
        return await _context.SaveChangesAsync() > 0;
    }

}