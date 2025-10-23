using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using RCLAPI.DTO;
using System.Net.Http.Json;
using Blazored.LocalStorage;

namespace RCLAPI.Services
{
    public class ApiService : IApiServices
    {
        private readonly ILogger<ApiService> _logger;
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        private List<ProdutoDTO> produtos;
        private List<Categoria> categorias;
        private ProdutoDTO _detalhesProduto;
        private readonly ILocalStorageService _localStorage;
        public ApiService(ILogger<ApiService> logger, HttpClient httpClient, ILocalStorageService localStorage)
        {
            _logger = logger;
            _httpClient = httpClient;
            _localStorage = localStorage;
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }
        // ********************* TOKEN  **********
        private async Task VerifyToken()
        {
            const string AccessTokenKey = "userAccessToken";
            try
            {
                var token = await _localStorage.GetItemAsStringAsync(AccessTokenKey);
                _logger.LogInformation($"VerifyToken - Token status: {(string.IsNullOrEmpty(token) ? "Não encontrado" : "Presente")}");

                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogInformation($"VerifyToken - Token não encontrado em {AccessTokenKey}");
                    // Aqui você pode adicionar lógica para redirecionar para o login
                    return;
                }

                // Verifica se o token está nas headers do HttpClient
                if (_httpClient.DefaultRequestHeaders.Authorization?.Parameter != token)
                {
                    _logger.LogInformation("VerifyToken - Atualizando token no HttpClient");
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar token");
            }
        }

        public async Task<(ImagemPerfil? ImagemPerfil, string? ErrorMessage)> GetImagemPerfilUsuario()
        {
            string endpoint = "api/Usuarios/imagemperfil";
            return await GetAsync<ImagemPerfil>(endpoint);
        }

        // ********************* Categorias  **********
        public async Task<List<Categoria>> GetCategorias()
        {
            string endpoint = $"api/Categorias";

            try
            {
                HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync($"{AppConfig.BaseUrl}{endpoint}");

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string content = await httpResponseMessage.Content.ReadAsStringAsync();
                    categorias = JsonSerializer.Deserialize<List<Categoria>>(content, _serializerOptions)!;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return null;
            }

            return categorias;
        }

        // ********************* Produtos  **********
        public async Task<(List<ProdutoDTO>? Produtos, string? ErrorMessage)> GetProdutos(string tipoProduto, string categoriaId)
        {
            string endpoint = $"api/Produtos?tipoProduto={tipoProduto}&categoriaId={categoriaId}";
            return await GetAsync<List<ProdutoDTO>>(endpoint);
        }

        public async Task<List<ProdutoDTO>> GetProdutosEspecificos(string produtoTipo, int? IdCategoria)
        {
            string endpoint = "";

            if (produtoTipo == "categoria" && IdCategoria != null)
            {
                endpoint = $"api/Produtos?tipoProduto=categoria&categoriaId={IdCategoria}";
            }
            else if (produtoTipo == "detalhe" && IdCategoria != null)
            {
                endpoint = $"api/Produtos?tipoProduto=categoria&categoriaId={IdCategoria}";
            }
            else if (produtoTipo == "promocao")
            {
                endpoint = $"api/Produtos?tipoProduto=promocao";
            }
            else if (produtoTipo == "maisvendido")
            {
                endpoint = $"api/Produtos?tipoProduto=maisvendido";
            }
            else if (produtoTipo == "todos")
            {
                endpoint = $"api/Produtos?tipoProduto=todos";
            }
            else if (produtoTipo == "populares")
            {
                endpoint = $"api/Produtos?tipoProduto=populares";
            }
            else
            {
                return null;
            }

            try
            {
                HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync($"{AppConfig.BaseUrl}{endpoint}");

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string content = await httpResponseMessage.Content.ReadAsStringAsync();
                    produtos = JsonSerializer.Deserialize<List<ProdutoDTO>>(content, _serializerOptions)!;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return null;
            }

            return produtos;
        }

        public async Task<ProdutoDTO> GetDetalheProduto(int IdProduto)
        {
            string endpoint = $"api/Produtos/{IdProduto}";
            string caminho = $"{AppConfig.BaseUrl}{endpoint}";

            try
            {
                HttpResponseMessage httpResponseMessage = await _httpClient.GetAsync(caminho);

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string content = await httpResponseMessage.Content.ReadAsStringAsync();
                    _detalhesProduto = JsonSerializer.Deserialize<ProdutoDTO>(content, _serializerOptions)!;
                    return _detalhesProduto;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return null;
            }
        }

        public async Task<(T? Data, string? ErrorMessage)> GetAsync<T>(string endpoint)
        {
            try
            {
            
                var response = await _httpClient.GetAsync(AppConfig.BaseUrl + endpoint);

                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<T>(responseString, _serializerOptions);
                    return (data ?? Activator.CreateInstance<T>(), null);
                }
                else
                {
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        string errorMessage = "Unauthorized";
                        _logger.LogWarning(errorMessage);
                        return (default, errorMessage);
                    }

                    string generalErrorMessage = $"Erro na requisição: {response.ReasonPhrase}";
                    _logger.LogError(generalErrorMessage);
                    return (default, generalErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return (default, $"Erro inesperado: {ex.Message}");
            }
        }

        internal async Task<ApiResponse<bool>> UploadImagemUtilizador(byte[] imageArray)
        {
            try
            {
                var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(imageArray), "imagem", "image.jpg");

                var response = await PostRequest("api/Usuarios/uploadfoto", content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage = response.StatusCode == HttpStatusCode.Unauthorized ? "Unauthorized"
                        : $"Erro ao enviar requisição HTTP: {response.StatusCode}";

                    _logger.LogError($"Erro ao enviar requisição HTTP: {response.StatusCode}");

                    return new ApiResponse<bool> { ErrorMessage = errorMessage };
                }
                return new ApiResponse<bool> { Data = true };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao fazer o upload da imagem do utilizador: {ex.Message}");
                return new ApiResponse<bool> { ErrorMessage = ex.Message };
            }
        }

        // *************** Gerir Favoritos ******************
        public async Task<List<ProdutoFavorito>> GetFavoritos(string utilizadorId)
        {
            string endpoint = $"api/Favoritos/{utilizadorId}";
            HttpResponseMessage response = await _httpClient.GetAsync($"{AppConfig.BaseUrl}{endpoint}");
            var responseString = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ProdutoFavorito>>(responseString, _serializerOptions);
        }

        public async Task<(bool Data, string? ErrorMessage)> ActualizaFavorito(string acao, int produtoId)
        {
            try
            {
                var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
                var response = await FavoritosPutRequest($"api/Favoritos/{produtoId}/{acao}", content);

                if (!response.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                else
                {
                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        string errorMessage = "Unauthorized";
                        _logger.LogWarning(errorMessage);
                        return (false, errorMessage);
                    }
                    string generalErrorMessage = $"Erro na requisição: {response.ReasonPhrase}";
                    _logger.LogError(generalErrorMessage);
                    return (false, generalErrorMessage);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return (false, $"Erro inesperado: {ex.Message}");
            }
        }

        private async Task<HttpResponseMessage> PostRequest(string uri, HttpContent content)
        {
            var enderecoURL = AppConfig.BaseUrl + uri;
            try
            {
                return await _httpClient.PostAsync(enderecoURL, content);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao enviar requisição POST para {uri}: {ex.Message}");
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        private async Task<HttpResponseMessage> FavoritosPutRequest(string uri, HttpContent content)
        {
            var enderecoUrl = AppConfig.BaseUrl + uri;
            try
            {
                return await _httpClient.PutAsync(enderecoUrl, content);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao enviar requisição PUT para {uri}: {ex.Message}");
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        // *************** Carrinho ******************
        // Implementação dos métodos do carrinho
        public async Task<(List<ItemCarrinhoCompra>? Items, string? ErrorMessage)> GetCarrinho()
        {
            try
            {
                const string AccessTokenKey = "userAccessToken";
                await VerifyToken();

                var token = await _localStorage.GetItemAsStringAsync(AccessTokenKey);
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogInformation($"Token de autorização não encontrado");
                    return (null, "Token de autorização não encontrado");
                }

                // Criar um novo HttpClient temporário sem BaseAddress
                using var client = new HttpClient();

                // Configurar os headers exatamente como no Swagger
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Usar a URL completa
                var url = "https://localhost:7250/api/Carrinho";
                _logger.LogInformation($"Fazendo requisição para: {url}");

                var response = await client.GetAsync(url);
                var responseString = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Response Status: {response.StatusCode}");
                _logger.LogInformation($"Response Content: {responseString}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (null, "Não autorizado. Por favor, faça login novamente.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    return (null, $"Erro ao buscar carrinho. Status: {response.StatusCode}");
                }

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<ItemCarrinhoCompra>>>();
                if (result == null )
                {
                    return (null, result?.ErrorMessage ?? "Erro desconhecido ao buscar carrinho");
                }

                return (result.Data, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar carrinho");
                return (null, $"Erro interno ao buscar carrinho: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> AdicionarItemCarrinho(ItemCarrinhoCompra item)
        {
            try
            {
                await VerifyToken();

                // Log do item antes do envio
                _logger.LogInformation($"Tentando adicionar item ao carrinho:");
                _logger.LogInformation($"ProdutoId: {item.ProdutoId}");
                _logger.LogInformation($"NomeProduto: {item.NomeProduto}");
                _logger.LogInformation($"Quantidade: {item.Quantidade}");
                _logger.LogInformation($"PrecoUnitario: {item.PrecoUnitario}");
                _logger.LogInformation($"ValorTotal: {item.ValorTotal}");
                _logger.LogInformation($"EstoqueDisponivel: {item.EstoqueDisponivel}");
                _logger.LogInformation($"ImagemProduto: {item.ImagemProduto}");

                // Log do token no header
                var authHeader = _httpClient.DefaultRequestHeaders.Authorization;
                _logger.LogInformation($"Token sendo enviado: {authHeader?.Parameter}");

                // Log da URL completa
                _logger.LogInformation($"URL da requisição: {AppConfig.BaseUrl}api/Carrinho/adicionar");

                // Serializa o objeto para ver exatamente o que está sendo enviado
                var jsonContent = JsonSerializer.Serialize(item, _serializerOptions);
                _logger.LogInformation($"JSON sendo enviado: {jsonContent}");

                var response = await _httpClient.PostAsJsonAsync($"{AppConfig.BaseUrl}api/Carrinho/adicionar", item);

                // Log do status code da resposta
                _logger.LogInformation($"Status Code da resposta: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Item adicionado com sucesso ao carrinho");
                    return (true, null);
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Erro ao adicionar item. Resposta da API: {errorMessage}");

                // Log dos headers da resposta
                _logger.LogInformation("Headers da resposta:");
                foreach (var header in response.Headers)
                {
                    _logger.LogInformation($"{header.Key}: {string.Join(", ", header.Value)}");
                }

                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exceção ao adicionar item ao carrinho: {ex.Message}");
                _logger.LogError($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    _logger.LogError($"Inner Exception: {ex.InnerException.Message}");
                }
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> RemoverItemCarrinho(int produtoId)
        {
            try
            {
                await VerifyToken();
                var response = await _httpClient.DeleteAsync($"{AppConfig.BaseUrl}api/Carrinho/{produtoId}");

                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao remover item do carrinho: {ex.Message}");
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> AtualizarQuantidadeCarrinho(int produtoId, int quantidade)
        {
            try
            {
                await VerifyToken();
                var updateModel = new { ProdutoId = produtoId, Quantidade = quantidade };
                var response = await _httpClient.PutAsJsonAsync(
                    $"{AppConfig.BaseUrl}api/Carrinho/quantidade",
                    updateModel);

                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao atualizar quantidade no carrinho: {ex.Message}");
                return (false, ex.Message);
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> MigrarCarrinhoLocal(List<ItemCarrinhoCompra> items)
        {
            try
            {
                await VerifyToken();
                var response = await _httpClient.PostAsJsonAsync(
                    $"{AppConfig.BaseUrl}api/Carrinho/migrar",
                    items);

                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao migrar carrinho local: {ex.Message}");
                return (false, ex.Message);
            }
        }

        /* *************** PEDIDOS *************** */
        public async Task<ApiResponse<int>> CriarPedido(CheckoutDTO checkoutDto)
        {
            try
            {
                await VerifyToken();

                var response = await _httpClient.PostAsJsonAsync(
                    $"{AppConfig.BaseUrl}api/Pedidos",
                    checkoutDto
                );

                var responseString = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"Resposta do servidor: {responseString}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
                    return result;
                }

                return new ApiResponse<int>
                {
                    ErrorMessage = $"Erro ao criar pedido: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao criar pedido: {ex.Message}");
                return new ApiResponse<int> { ErrorMessage = ex.Message };
            }
        }
        public async Task<ApiResponse<List<PedidoDTO>>> GetMeusPedidos()
        {
            try
            {
                await VerifyToken();

                var response = await _httpClient.GetAsync(
                    $"{AppConfig.BaseUrl}api/Pedidos/meus-pedidos"
                );

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<PedidoDTO>>>();
                    return result;
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                _logger.LogError($"Erro ao obter pedidos: {errorMessage}");
                return new ApiResponse<List<PedidoDTO>> { ErrorMessage = errorMessage };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao obter pedidos: {ex.Message}");
                return new ApiResponse<List<PedidoDTO>> { ErrorMessage = ex.Message };
            }
        }

        public async Task<ApiResponse<PedidoDTO>> GetPedido(int pedidoId)
        {
            try
            {
                await VerifyToken();

                var response = await _httpClient.GetAsync(
                    $"{AppConfig.BaseUrl}api/Pedidos/{pedidoId}"
                );

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<PedidoDTO>>();
                    return result;
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                return new ApiResponse<PedidoDTO> { ErrorMessage = errorMessage };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao obter pedido: {ex.Message}");
                return new ApiResponse<PedidoDTO> { ErrorMessage = ex.Message };
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> LimparCarrinho()
        {
            try
            {
                await VerifyToken();
                var response = await _httpClient.DeleteAsync($"{AppConfig.BaseUrl}api/Carrinho");

                if (response.IsSuccessStatusCode)
                {
                    return (true, null);
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                return (false, errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao limpar carrinho: {ex.Message}");
                return (false, ex.Message);
            }
        }

    }
}