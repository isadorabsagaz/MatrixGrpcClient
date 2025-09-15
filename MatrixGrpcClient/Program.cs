using Grpc.Net.Client;
using MatrixGrpcServer;

var channel = GrpcChannel.ForAddress("http://localhost:5171");
var client = new MatrixWorker.MatrixWorkerClient(channel); 

var request = new MultiplyBlockRequest { StartRow = 0, EndRow = 3 };
var response = await client.MultiplyBlockAsync(request);

Console.WriteLine($"'{response.ResultRows.Count}' lines received from the front-end");