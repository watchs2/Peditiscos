using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using RCLAPI.DTO;

namespace RCLComum.Services
{
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private const string AccessTokenKey = "userAccessToken";
        private const string UserNameKey = "userName";
        private readonly ILocalStorageService _localStorage;
        private readonly HttpClient _httpClient;

        public AuthStateProvider(ILocalStorageService localStorage, HttpClient httpClient)
        {
            _localStorage = localStorage;
            _httpClient = httpClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsStringAsync(AccessTokenKey);
                var userName = await _localStorage.GetItemAsStringAsync(UserNameKey);

                if (string.IsNullOrEmpty(token))
                {
                    return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userName ?? "Usuário"),
                    new Claim(ClaimTypes.Authentication, token)
                };

                var identity = new ClaimsIdentity(claims, "jwt");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }
        }

        public async Task MarkUserAsAuthenticated(Token tokenResponse)
        {
            await _localStorage.SetItemAsync(AccessTokenKey, tokenResponse.AccessToken);
            await _localStorage.SetItemAsync(UserNameKey, tokenResponse.UtilizadorNome);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokenResponse.AccessToken);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, tokenResponse.UtilizadorNome),
                new Claim(ClaimTypes.NameIdentifier, tokenResponse.UtilizadorId),
                new Claim(ClaimTypes.Authentication, tokenResponse.AccessToken)
            };

            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task MarkUserAsLoggedOut()
        {
            await _localStorage.RemoveItemAsync(AccessTokenKey);
            await _localStorage.RemoveItemAsync(UserNameKey);

            _httpClient.DefaultRequestHeaders.Authorization = null;

            var identity = new ClaimsIdentity();
            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task<string> GetToken()
        {
            return await _localStorage.GetItemAsStringAsync(AccessTokenKey);
        }

        public async Task<string> GetUserName()
        {
            return await _localStorage.GetItemAsStringAsync(UserNameKey);
        }
    }
}