using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ProdutosBlazor.Components;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using RCLProdutos.Services.Interfaces;
using RCLProdutos.Services;
using RCLComum.Services;
using RCLAPI.Services;
using RCLComum.Services.Carrinho;
using Blazored.LocalStorage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configuração do HttpClient
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7213")
});

// Serviços de Autenticação
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();

// Registro correto dos serviços de autenticação
builder.Services.AddScoped<AuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<AuthStateProvider>());
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthenticationApiService, AuthenticationApiService>();

// Outros serviços da aplicação
builder.Services.AddScoped<ISliderUtilsServices, SliderUtilsServices>();
builder.Services.AddScoped<ICardsUtilsServices, CardsUtilsServices>();
builder.Services.AddScoped<IApiServices>(sp =>
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    var logger = sp.GetRequiredService<ILogger<ApiService>>();
    var localStorage = sp.GetRequiredService<ILocalStorageService>();
    return new ApiService(logger, httpClient, localStorage);
});
builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
