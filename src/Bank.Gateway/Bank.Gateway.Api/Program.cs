using Bank.Gateway.Api.Api.Endpoint;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

var app = builder.Build();
ApiGatewayEndpoint.GatewayEndpoint(app);
app.Run();

