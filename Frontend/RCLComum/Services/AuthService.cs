using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using RCLAPI.Services;
using RCLAPI.DTO;
using RCLComum.Services.Carrinho;

namespace RCLComum.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthenticationApiService _authApi;
        private readonly AuthStateProvider _authStateProvider;
        private readonly ICarrinhoService _carrinhoService;
        public AuthService(
       IAuthenticationApiService authApi,
       AuthenticationStateProvider authStateProvider,
       ICarrinhoService carrinhoService) // Adicionar isso
        {
            _authApi = authApi;
            _authStateProvider = (AuthStateProvider)authStateProvider;
            _carrinhoService = carrinhoService;
        }

        public async Task<bool> Login(string email, string password)
        {
            var response = await _authApi.Login(email, password);
            if (response.Data != null)
            {
                await _authStateProvider.MarkUserAsAuthenticated(response.Data);
                await _carrinhoService.MigrarCarrinhoLocalParaServidor();
                return true;
            }
            return false;
        }

        public async Task<bool> Register(string nome, string apelido, string email, string password, long? nif)
        {
            var response = await _authApi.RegistarUtilizador(nome, apelido, email, password, nif);
            return response.Data;
        }

        public async Task Logout()
        {
            await _authStateProvider.MarkUserAsLoggedOut();
        }
    }
}