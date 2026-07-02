using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("downstream", client =>
    client.BaseAddress = new Uri("http://localhost:5100"));

var app = builder.Build();

app.MapGet("/", () => new { Bff = "Mobile", Endpoint = "/dashboard/42" });

app.MapGet("/dashboard/{userId:int}", async (int userId, IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("downstream");
    var user = await GetRequired<UserProfile>(client, $"/user/{userId}");
    var cart = await GetRequired<CartSummary>(client, $"/cart/{userId}");
    var payment = await GetRequired<PaymentSummary>(client, $"/payment/methods/{userId}");

    return Results.Ok(new
    {
        Frontend = "mobile",
        Hello = user.DisplayName,
        BadgeCount = cart.ItemCount,
        TotalDue = $"{cart.Currency} {cart.Total:0.00}",
        PayWith = payment.WalletReady ? "Wallet" : payment.DefaultMethod
    });
});

app.Run("http://localhost:5202");

static async Task<T> GetRequired<T>(HttpClient client, string path)
{
    return await client.GetFromJsonAsync<T>(path)
        ?? throw new InvalidOperationException($"No response from {path}.");
}

record UserProfile(int Id, string DisplayName, string Email, string Tier);
record CartSummary(int ItemCount, decimal Total, string Currency, string[] Items);
record PaymentSummary(string DefaultMethod, bool WalletReady, decimal CreditLimit);
