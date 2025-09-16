using MatrixGrpcClient.Services;
using MatrixGrpcServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();
    
app.MapGrpcService<MatrixWorkerService>();
app.MapGet("/", () => "Worker is running. Use gRPC client.");

app.Run();