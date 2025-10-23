using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RCLAPI.DTO;
using RCLAPI;
using RCLAPI.Services;


 
    public class AuthenticationApiService : IAuthenticationApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthenticationApiService> _logger;
        private readonly JsonSerializerOptions _serializerOptions;

        public AuthenticationApiService(HttpClient httpClient, ILogger<AuthenticationApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

    public async Task<ApiResponse<Token>> Login(string email, string password)
    {
        var loginPayload = new { Email = email, Password = password };
        var jsonContent = JsonSerializer.Serialize(loginPayload);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("https://localhost:7250/api/Utilizadores/LoginUser", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var tokenResponse = JsonSerializer.Deserialize<Token>(responseBody, _serializerOptions);
                return new ApiResponse<Token> { Data = tokenResponse };
            }
            else
            {
                _logger.LogWarning($"Falha no login: {responseBody}");
                return new ApiResponse<Token> { ErrorMessage = $"Erro {response.StatusCode}: {responseBody}" };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erro ao realizar login: {ex.Message}");
            return new ApiResponse<Token> { ErrorMessage = $"Erro de requisição: {ex.Message}" };
        }
    }

    public async Task<ApiResponse<bool>> RegistarUtilizador(string nome, string apelido, string email, string password, long? nif)
    {
            var novoUsuario = new
            {
                Email = email,
                Password = password,
                Nome = nome,
                Apelido = apelido,
                Nif = nif
            };

            var jsonContent = JsonSerializer.Serialize(novoUsuario);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("https://localhost:7250/api/Utilizadores/RegistarUser", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Usuário registrado com sucesso.");
                    return new ApiResponse<bool> { Data = true };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Erro no registro. Status Code: {response.StatusCode}, Detalhes: {errorContent}");
                    return new ApiResponse<bool> { ErrorMessage = $"Erro {response.StatusCode}: {errorContent}" };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao registrar usuário: {ex.Message}");
                return new ApiResponse<bool> { ErrorMessage = $"Erro de requisição: {ex.Message}" };
            }
        }
    }
