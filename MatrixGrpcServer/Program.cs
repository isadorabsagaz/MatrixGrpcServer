using System.Diagnostics;
using MatrixGrpcServer;
using MatrixGrpcServer.IO;
using MatrixGrpcServer.Models;
using MatrixGrpcServer.Services;

var builder = WebApplication.CreateBuilder(args);

var A = Reader.ReadMatrix("C://Users////isado//RiderProjects//MatrixMultiplicator//MatrixMultiplicator//files//matA.txt");
var B = Reader.ReadMatrix("C://Users////isado//RiderProjects//MatrixMultiplicator//MatrixMultiplicator//files//matB.txt");

builder.Services.AddSingleton(new MatrixData(A, B)); 

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<MatrixWorkerService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client.");

app.Lifetime.ApplicationStarted.Register(async void () =>
{
    try
    {
        Console.WriteLine("Distribuing work...");

        var watchWithTasks = Stopwatch.StartNew();
        Console.WriteLine("Watch started...");
        
        var coordinator = new MatrixCoordinatorService();
        var C = await coordinator.DistributeAndMultiply(A, B); 
        watchWithTasks.Stop();
        
        Console.WriteLine($"Execution time: {watchWithTasks.ElapsedMilliseconds} ms");
    
        Writer.WriteMatrix(C, "C://Users////isado//RiderProjects//MatrixMultiplicator//MatrixMultiplicator//files//matC.txt");
        Console.WriteLine("Matrix C generated! Results at 'matC.txt'");
    }
    catch (Exception e)
    {
        throw; // TODO handle exception
    }
}); 

app.Run();

