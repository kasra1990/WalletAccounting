using WalletAccounting.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices(builder.Configuration);
builder.AddLog();
var app = builder.Build();

app.UseMiddleware();

await app.RunAsync();
