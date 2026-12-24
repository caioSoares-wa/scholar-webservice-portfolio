using front;
using front.Auth;
using front.Services;
using front.StateContainers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;


using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);


builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//adicionando DI 

builder.Services.AddLocalStorageServices();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<UsuarioStateContainer>();
builder.Services.AddScoped<AlunoPefilService>();
builder.Services.AddScoped<AdminFrontService>();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5266") });


builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();


builder.Services.AddScoped<CustomAuthStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());


builder.Services.AddMudServices();




await builder.Build().RunAsync();
