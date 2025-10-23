using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RESTfulAPI.Data;
using RESTfulAPI.Dto;
using RESTfulAPI.Entities;
using RESTfulAPI.Repositories;

[Route("api/[controller]")]
[ApiController]
// [Authorize]  // Comentado temporariamente para teste
public class PedidosController : ControllerBase
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PedidosController(
        IPedidoRepository pedidoRepository,
        UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _pedidoRepository = pedidoRepository;
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
    }

    private async Task<string> GetUserId()
    {
        var user = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext.User);
        return user?.Id ?? "test-user-id";
    }

    [HttpGet("meus-pedidos")]
    public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDTO>>>> GetMeusPedidos()
    {
        try
        {
            var userId = await GetUserId();
            var pedidos = await _pedidoRepository.ObterPedidosUsuario(userId);

            var pedidosDto = pedidos.Select(p => new PedidoDTO
            {
                Id = p.Id,
                UserId = p.UserId,
                DataPedido = p.DataPedido,
                ValorTotal = p.ValorTotal,
                Status = p.Status,
                Nome = p.Nome,
                Apelido = p.Apelido,
                Rua = p.Rua,
                Numero = p.Numero,
                Complemento = p.Complemento,
                Cidade = p.Cidade,
                CodigoPostal = p.CodigoPostal,
                Itens = p.Itens.Select(i => new PedidoItemDTO
                {
                    Id = i.Id,
                    PedidoId = i.PedidoId,
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.NomeProduto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    SubTotal = i.SubTotal
                }).ToList()
            });

            return Ok(new ApiResponse<IEnumerable<PedidoDTO>> { Data = pedidosDto });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<IEnumerable<PedidoDTO>>
            {
                ErrorMessage = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<int>>> CriarPedido([FromBody] CheckoutDTO checkoutDto)
    {
        try
        {
            var userId = await GetUserId();

            var pedido = new Pedido
            {
                UserId = userId,
                DataPedido = DateTime.UtcNow,
                ValorTotal = checkoutDto.ValorTotal,
                Status = "Pendente",
                Nome = checkoutDto.Endereco.Nome,
                Apelido = checkoutDto.Endereco.Apelido,
                Rua = checkoutDto.Endereco.Rua,
                Numero = checkoutDto.Endereco.Numero,
                Complemento = checkoutDto.Endereco.Complemento,
                Cidade = checkoutDto.Endereco.Cidade,
                CodigoPostal = checkoutDto.Endereco.CodigoPostal,
                Itens = checkoutDto.Itens.Select(item => new PedidoItem
                {
                    ProdutoId = item.ProdutoId,
                    NomeProduto = item.NomeProduto,
                    Quantidade = item.Quantidade,
                    PrecoUnitario = item.PrecoUnitario,
                    SubTotal = item.Quantidade * item.PrecoUnitario
                }).ToList()
            };

            var pedidoCriado = await _pedidoRepository.CriarPedido(pedido);
            return Ok(new ApiResponse<int> { Data = pedidoCriado.Id });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<int> { ErrorMessage = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PedidoDTO>>> GetPedido(int id)
    {
        try
        {
            var userId = await GetUserId();
            var pedido = await _pedidoRepository.ObterPedido(id);

            if (pedido == null)
                return NotFound(new ApiResponse<PedidoDTO>
                {
                    ErrorMessage = "Pedido não encontrado"
                });

            if (pedido.UserId != userId)
                return Forbid();

            var pedidoDto = new PedidoDTO
            {
                Id = pedido.Id,
                UserId = pedido.UserId,
                DataPedido = pedido.DataPedido,
                ValorTotal = pedido.ValorTotal,
                Status = pedido.Status,
                Nome = pedido.Nome,
                Apelido = pedido.Apelido,
                Rua = pedido.Rua,
                Numero = pedido.Numero,
                Complemento = pedido.Complemento,
                Cidade = pedido.Cidade,
                CodigoPostal = pedido.CodigoPostal,
                Itens = pedido.Itens.Select(i => new PedidoItemDTO
                {
                    Id = i.Id,
                    PedidoId = i.PedidoId,
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.NomeProduto,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    SubTotal = i.SubTotal
                }).ToList()
            };

            return Ok(new ApiResponse<PedidoDTO> { Data = pedidoDto });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<PedidoDTO>
            {
                ErrorMessage = ex.Message
            });
        }
    }
}