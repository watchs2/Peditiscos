using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Data;
using RESTfulAPI.Dto;
using RESTfulAPI.Entities;
using RESTfulAPI.Repositories;

[Route("api/[controller]")]
[ApiController]
// [Authorize]  // Comentado temporariamente para teste
public class CarrinhoController : ControllerBase
{
    private readonly ICarrinhoRepository _carrinhoRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CarrinhoController(
        ICarrinhoRepository carrinhoRepository,
        UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _carrinhoRepository = carrinhoRepository;
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
    }

    private async Task<string> GetUserId()
    {
        var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
        // Para teste, retornar um ID fixo se o usuário for nulo
        return user?.Id ?? "test-user-id";
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ItemCarrinhoCompra>>>> GetCarrinho()
    {
        try
        {
            var userId = await GetUserId();
            // Removido temporariamente para teste
            /*if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<List<ItemCarrinhoCompra>>
                {
                    ErrorMessage = "Usuário não autenticado"
                });*/

            var carrinhoItems = await _carrinhoRepository.GetCarrinhoByUserId(userId);

            var itemsDto = carrinhoItems.Select(item => new ItemCarrinhoCompra
            {
                ProdutoId = item.ProdutoId,
                NomeProduto = item.NomeProduto,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                ValorTotal = item.ValorTotal,
                EstoqueDisponivel = item.EstoqueDisponivel,
                ImagemProduto = item.ImagemProduto
            }).ToList();

            return Ok(new ApiResponse<List<ItemCarrinhoCompra>>
            {
                Data = itemsDto
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<List<ItemCarrinhoCompra>>
            {
                ErrorMessage = ex.Message
            });
        }
    }

    [HttpPost("adicionar")]
    public async Task<ActionResult<ApiResponse<bool>>> AdicionarItem(ItemCarrinhoCompra dto)
    {
        try
        {
            var userId = await GetUserId();
            /*if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<bool> { ErrorMessage = "Utilizador não autenticado" });*/

            var item = new CarrinhoItem
            {
                UserId = userId,
                ProdutoId = dto.ProdutoId,
                NomeProduto = dto.NomeProduto,
                Quantidade = dto.Quantidade,
                PrecoUnitario = dto.PrecoUnitario,
                ValorTotal = dto.ValorTotal,
                EstoqueDisponivel = dto.EstoqueDisponivel,
                ImagemProduto = dto.ImagemProduto,
                DataAdicionado = DateTime.UtcNow
            };

            await _carrinhoRepository.AddItem(item);
            return Ok(new ApiResponse<bool> { Data = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool> { ErrorMessage = ex.Message });
        }
    }

    [HttpDelete("{produtoId}")]
    public async Task<ActionResult<ApiResponse<bool>>> RemoverItem(int produtoId)
    {
        try
        {
            var userId = await GetUserId();
            /*if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<bool> { ErrorMessage = "Usuário não autenticado" });*/

            var result = await _carrinhoRepository.RemoveItem(userId, produtoId);
            return Ok(new ApiResponse<bool> { Data = result });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool> { ErrorMessage = ex.Message });
        }
    }

    [HttpPut("quantidade")]
    public async Task<ActionResult<ApiResponse<bool>>> AtualizarQuantidade([FromBody] AtualizarQuantidadeDTO dto)
    {
        try
        {
            var userId = await GetUserId();
            /*if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<bool> { ErrorMessage = "Usuário não autenticado" });*/

            var result = await _carrinhoRepository.UpdateQuantidade(userId, dto.ProdutoId, dto.Quantidade);
            return Ok(new ApiResponse<bool> { Data = result });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool> { ErrorMessage = ex.Message });
        }
    }

    [HttpPost("migrar")]
    public async Task<ActionResult<ApiResponse<bool>>> MigrarCarrinhoLocal([FromBody] List<ItemCarrinhoCompra> itens)
    {
        try
        {
            var userId = await GetUserId();
            /*if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<bool> { ErrorMessage = "Usuário não autenticado" });*/

            foreach (var dto in itens)
            {
                var item = new CarrinhoItem
                {
                    UserId = userId,
                    ProdutoId = dto.ProdutoId,
                    NomeProduto = dto.NomeProduto,
                    Quantidade = dto.Quantidade,
                    PrecoUnitario = dto.PrecoUnitario,
                    ValorTotal = dto.ValorTotal,
                    EstoqueDisponivel = dto.EstoqueDisponivel,
                    ImagemProduto = dto.ImagemProduto,
                    DataAdicionado = DateTime.UtcNow
                };
                await _carrinhoRepository.AddItem(item);
            }
            return Ok(new ApiResponse<bool> { Data = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool> { ErrorMessage = ex.Message });
        }
    }
    [HttpDelete("limpar")]
    public async Task<ActionResult<ApiResponse<bool>>> LimparCarrinho()
    {
        try
        {
            var userId = await GetUserId();

            var result = await _carrinhoRepository.ClearCarrinho(userId);
            return Ok(new ApiResponse<bool> { Data = result });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool> { ErrorMessage = ex.Message });
        }
    }
}