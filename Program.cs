using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BiletRezervasyonSistemi;
using BiletRezervasyonSistemi.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient - Backend API'ye bağlanmak için
// HttpClient - Varsayılan (Local)
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) 
});

// HttpClient - Backend API
builder.Services.AddHttpClient("BackendApi", client => 
{
    client.BaseAddress = new Uri("http://localhost:5235"); 
});

// LocalStorage servisi
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

// Rezervasyon state servisi (Scoped)
builder.Services.AddScoped<ReservationStateService>();

// Trip servisi
builder.Services.AddScoped<TripService>();

await builder.Build().RunAsync();

