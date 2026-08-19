using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyMedia.Frontend.Data;
using MyMedia.Frontend.Interfaces;
using MyMedia.Frontend.Services;


namespace MyMedia.Frontend
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // CORREÇÃO: Registrar HttpClient normalmente
            builder.Services.AddScoped<HttpClient>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IProdutoService, ProdutoService>();
            builder.Services.AddScoped<ICategoriaService, CategoriaService>();
            builder.Services.AddScoped<ISubCategoriaService, SubCategoriaService>();
            builder.Services.AddScoped<IEncomendaService, EncomendaService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<EncomendaAdminService>();
            builder.Services.AddScoped<ICarrinhoService, CarrinhoService>();
            builder.Services.AddSingleton<UserRoleService>();

            //Autenticação e Autorização
            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthenticationStateProvider>());
            builder.Services.AddScoped<UserRoleService>();
            builder.Services.AddAuthorizationCore();


            //builder.Services.AddHttpClient("api", client =>
            //{
            //    client.BaseAddress = new Uri("https://localhost:7204/");
            //});


            
            // Configuração do Dev Tunnel
            builder.Services.AddHttpClient("api", client =>
            {
                client.BaseAddress = new Uri("https://fmj74mdl-7204.uks1.devtunnels.ms");
            });

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}