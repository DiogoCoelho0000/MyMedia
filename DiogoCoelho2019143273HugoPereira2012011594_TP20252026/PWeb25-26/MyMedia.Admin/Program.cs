using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyMedia.Admin.Authentication;
using MyMedia.Admin.Components;
using MyMedia.Admin.Components.Account;
using MyMedia.Admin.Data;
using MyMedia.Admin.Interfaces;
using MyMedia.Admin.Services;

var builder = WebApplication.CreateBuilder(args);

// Serviços
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ISubCategoriaService, SubCategoriaService>();
builder.Services.AddScoped<IEncomendaService, EncomendaService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<EncomendaAdminService>();
builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();

//Autenticação e Autorização
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthenticationStateProvider>());
builder.Services.AddScoped<UserRoleService>();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Local Storage
builder.Services.AddBlazoredLocalStorage();
//builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();

//builder.Services.AddSingleton<UserRoleService>();
//builder.Services.AddScoped<JwtHandler>();
//builder.Services.AddTransient<JwtHandler>();

// Configuração do Dev Tunnel
// Teste
builder.Services.AddHttpClient("api", client =>
{
    client.BaseAddress = new Uri("https://fmj74mdl-7204.uks1.devtunnels.ms");
});

// HttpClient para a API
//builder.Services.AddHttpClient("api", client =>
//{
//    client.BaseAddress = new Uri("https://localhost:7204/");
//});



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
