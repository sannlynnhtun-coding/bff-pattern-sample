var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new
{
    Service = "Fake downstream services",
    Endpoints = new[]
    {
        "/user/42",
        "/auth/session/42",
        "/cart/42",
        "/payment/methods/42"
    }
});

var users = app.MapGroup("/user");
users.MapGet("/{id:int}", (int id) =>
    new UserProfile(id, "Sann Lynn", "sann@example.com", id % 2 == 0 ? "Gold" : "Standard"));

var auth = app.MapGroup("/auth");
auth.MapGet("/session/{userId:int}", (int userId) =>
    new SessionInfo(userId, true, new[] { "dashboard:read", "cart:read", "payments:read" }));

var cart = app.MapGroup("/cart");
cart.MapGet("/{userId:int}", (int userId) =>
    new CartSummary(3, 128.75m, "USD", new[] { "Keyboard", "USB-C Hub", "Notebook" }));

var payment = app.MapGroup("/payment");
payment.MapGet("/methods/{userId:int}", (int userId) =>
    new PaymentSummary("Visa **** 4242", true, 750m));

app.Run("http://localhost:5100");

record UserProfile(int Id, string DisplayName, string Email, string Tier);
record SessionInfo(int UserId, bool SignedIn, string[] Scopes);
record CartSummary(int ItemCount, decimal Total, string Currency, string[] Items);
record PaymentSummary(string DefaultMethod, bool WalletReady, decimal CreditLimit);
