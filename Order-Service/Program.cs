//using Order_Service.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//builder.Services.AddGrpc();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//app.MapGrpcService<GreeterService>();
//app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

//app.Run();
using Services;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Kestrel
builder.WebHost.ConfigureKestrel(options =>
{
	options.ListenLocalhost(5291, o => o.Protocols =
		Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2);
});

builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.MapGet("/create-order/{userId}", async (string userId, OrderService orderService) =>
{
	var result = await orderService.CreateOrderAsync(userId);
	return Results.Ok(result);
});

app.Run();

