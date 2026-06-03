using BlazorApp1.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapGet("/viacep", async ( HttpContext item ) =>
{
    string estado = item.Request.Query["estado"].ToString();
    string cidade = item.Request.Query["cidade"].ToString();
    string rua = item.Request.Query["rua"].ToString();

    string url = $"https://viacep.com.br/ws/{estado}/{cidade}/{rua}/json/";

    using HttpClient pega = new HttpClient();
    string texto = await pega.GetStringAsync(url);
    return Results.Content( texto , "application/json" ) ;



});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
