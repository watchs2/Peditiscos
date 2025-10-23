using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using RCLAPI.DTO;
using RCLAPI.Services;

namespace RCLComum.Services.Carrinho
{
    public class CarrinhoService : ICarrinhoService
    {
        private const string CARRINHO_KEY = "carrinho_local";
        private readonly ILocalStorageService _localStorage;
        private readonly AuthStateProvider _authStateProvider;
        private readonly IApiServices _apiServices;

        public CarrinhoService(
            ILocalStorageService localStorage,
            AuthStateProvider authStateProvider,
            IApiServices apiServices)
        {
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
            _apiServices = apiServices;
        }

        public async Task<ApiResponse<bool>> AdicionarItem(ItemCarrinhoCompra item)
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    return await AdicionarItemLocal(item);
                }

                var result = await _apiServices.AdicionarItemCarrinho(item);
                return new ApiResponse<bool>
                {
                    Data = result.Success,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }

        private async Task<ApiResponse<bool>> AdicionarItemLocal(ItemCarrinhoCompra item)
        {
            var carrinhoAtual = await ObterCarrinhoLocal();
            var itemExistente = carrinhoAtual.FirstOrDefault(i => i.ProdutoId == item.ProdutoId);

            if (itemExistente != null)
            {
                itemExistente.Quantidade += item.Quantidade;
                itemExistente.ValorTotal = itemExistente.Quantidade * itemExistente.PrecoUnitario;
            }
            else
            {
                if (item.ImagemProduto?.Length > 1024 * 1024)
                {
                    item.ImagemProduto = null;
                }
                carrinhoAtual.Add(item);
            }

            await _localStorage.SetItemAsync(CARRINHO_KEY, carrinhoAtual);
            return new ApiResponse<bool> { Data = true };
        }

        public async Task<ApiResponse<List<ItemCarrinhoCompra>>> ObterCarrinho()
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    var carrinhoLocal = await ObterCarrinhoLocal();
                    return new ApiResponse<List<ItemCarrinhoCompra>> { Data = carrinhoLocal };
                }

                var result = await _apiServices.GetCarrinho();
                return new ApiResponse<List<ItemCarrinhoCompra>>
                {
                    Data = result.Items,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ItemCarrinhoCompra>> { ErrorMessage = ex.Message };
            }
        }

        public async Task<ApiResponse<bool>> RemoverItem(int produtoId)
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    var carrinhoLocal = await ObterCarrinhoLocal();
                    carrinhoLocal.RemoveAll(i => i.ProdutoId == produtoId);
                    await _localStorage.SetItemAsync(CARRINHO_KEY, carrinhoLocal);
                    return new ApiResponse<bool> { Data = true };
                }

                var result = await _apiServices.RemoverItemCarrinho(produtoId);
                return new ApiResponse<bool>
                {
                    Data = result.Success,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }

        public async Task<ApiResponse<bool>> AtualizarQuantidade(int produtoId, int quantidade)
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    var carrinhoLocal = await ObterCarrinhoLocal();
                    var item = carrinhoLocal.FirstOrDefault(i => i.ProdutoId == produtoId);
                    if (item != null)
                    {
                        item.Quantidade = quantidade;
                        item.ValorTotal = item.Quantidade * item.PrecoUnitario;
                        await _localStorage.SetItemAsync(CARRINHO_KEY, carrinhoLocal);
                    }
                    return new ApiResponse<bool> { Data = true };
                }

                var result = await _apiServices.AtualizarQuantidadeCarrinho(produtoId, quantidade);
                return new ApiResponse<bool>
                {
                    Data = result.Success,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }

        public async Task<ApiResponse<bool>> MigrarCarrinhoLocalParaServidor()
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    return new ApiResponse<bool> { Data = false, ErrorMessage = "Utilizador não autenticado" };
                }

                var carrinhoLocal = await ObterCarrinhoLocal();
                if (!carrinhoLocal.Any())
                {
                    return new ApiResponse<bool> { Data = true };
                }

                var result = await _apiServices.MigrarCarrinhoLocal(carrinhoLocal);
                if (result.Success)
                {
                    await _localStorage.RemoveItemAsync(CARRINHO_KEY);
                }

                return new ApiResponse<bool>
                {
                    Data = result.Success,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }

        public async Task<ApiResponse<bool>> LimparCarrinho()
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                if (!authState.User.Identity.IsAuthenticated)
                {
                    await _localStorage.RemoveItemAsync(CARRINHO_KEY);
                    return new ApiResponse<bool> { Data = true };
                }

                var result = await _apiServices.LimparCarrinho();
                return new ApiResponse<bool>
                {
                    Data = result.Success,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }
        private async Task<List<ItemCarrinhoCompra>> ObterCarrinhoLocal()
        {
            try
            {
                var carrinho = await _localStorage.GetItemAsync<List<ItemCarrinhoCompra>>(CARRINHO_KEY);

                if (carrinho != null)
                {
                    carrinho = carrinho.Where(item =>
                        item != null &&
                        item.ProdutoId > 0 &&
                        item.Quantidade > 0 &&
                        item.PrecoUnitario >= 0
                    ).Select(item => new ItemCarrinhoCompra
                    {
                        ProdutoId = item.ProdutoId,
                        NomeProduto = item.NomeProduto,
                        Quantidade = item.Quantidade,
                        PrecoUnitario = item.PrecoUnitario,
                        ValorTotal = item.ValorTotal,
                        EstoqueDisponivel = item.EstoqueDisponivel,
                        ImagemProduto = item.ImagemProduto?.Length > 0 ? item.ImagemProduto : null
                    }).ToList();
                }

                return carrinho ?? new List<ItemCarrinhoCompra>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter carrinho local: {ex.Message}");
                await _localStorage.RemoveItemAsync(CARRINHO_KEY);
                return new List<ItemCarrinhoCompra>();
            }
        }
    }
}