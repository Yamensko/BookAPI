using BookWeb.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient("BookApi", client => client.BaseAddress = new Uri("https://localhost:7016/"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/covers/{fileName}", async (string fileName, IHttpClientFactory httpClientFactory) =>
{
    var httpClient = httpClientFactory.CreateClient("BookApi");
    var response = await httpClient.GetAsync($"covers/{Uri.EscapeDataString(fileName)}");
    if (!response.IsSuccessStatusCode)
    {
        return Results.NotFound();
    }
    var picture = await response.Content.ReadAsByteArrayAsync();
    return Results.File(picture, response.Content.Headers.ContentType?.ToString());
});
    
app.Run();
