using Grpc.Net.Client;
using MatrixGrpcServer.Models;

namespace MatrixGrpcServer.Services;

public class MatrixCoordinatorService
{
    private readonly List<string> workers =
    [
        "https://localhost:5000",
       // "https://localhost:5002"
    ];

    public async Task<Matrix> DistributeAndMultiply(Matrix A, Matrix B)
    {
        var C = new Matrix(A.Rows, B.Columns);
        var tasks = new List<Task>();

        int rowsPerWorker = (int)Math.Ceiling((double)A.Rows / workers.Count);

        for (int w = 0; w < workers.Count; w++)
        {
            int startRow = w * rowsPerWorker;
            int endRow = Math.Min(startRow + rowsPerWorker, A.Rows);

            if (startRow >= endRow) break;

            var workerAddress = workers[w];
            tasks.Add(Task.Run(async () =>
            {
                using var channel = GrpcChannel.ForAddress(workerAddress);
                var client = new MatrixWorker.MatrixWorkerClient(channel);

                var request = new MultiplyBlockRequest
                {
                    StartRow = startRow,
                    EndRow = endRow
                };

                for (int i = startRow; i < endRow; i++)
                {
                    var row = new Row();
                    row.Values.AddRange(A.GetRow(i));
                    request.RowsA.Add(row);
                }

                for (int i = 0; i < B.Rows; i++)
                {
                    var row = new Row();
                    row.Values.AddRange(B.GetRow(i));
                    request.RowsB.Add(row);
                }
                
                var result = await client.MultiplyBlockAsync(request);

                int r = 0;
                foreach (var row in result.ResultRows)
                {
                    C.SetRow(result.StartRow + r, row.Values.ToArray());
                    r++;
                }
            }));
        }

        await Task.WhenAll(tasks);
        return C;
    }
}