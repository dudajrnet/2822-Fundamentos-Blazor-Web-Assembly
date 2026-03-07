using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DudaJuniorTest;
using DudaJuniorTest.Models;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<List<Category>>();

builder.Services.AddSingleton<Category>();

// builder.Services.AddScoped(x => new HttpClient
// {
//     BaseAddress = new Uri("http://localhost:5095/")
// });

await builder.Build().RunAsync();
