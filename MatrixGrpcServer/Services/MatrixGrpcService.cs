using Grpc.Core;
using MatrixGrpcServer.Models;

namespace MatrixGrpcServer.Services;

public class MatrixWorkerService(MatrixData matrices) : MatrixWorker.MatrixWorkerBase
{
    private readonly MatrixData _matrices = matrices;

    public override Task<MultiplyBlockResponse> MultiplyBlock(MultiplyBlockRequest request, ServerCallContext context)
    {
        int numRowsA = _matrices.A.Rows;
        int numColsB = _matrices.B.Columns;
        int numColsA = _matrices.A.Columns;

        var result = new Matrix(numRowsA, numColsB);

        for (int i = 0; i < numRowsA; i++)
        {
            for (int j = 0; j < numColsB; j++)
            {
                float sum = 0;
                for (int k = 0; k < numColsA; k++)
                {
                    sum += request.RowsA[i].Values[k] * _matrices.B[k, j];
                }

                result[i, j] = sum;
            }
        }

        var response = new MultiplyBlockResponse
        {
            StartRow = request.StartRow,
        };

        for (int i = 0; i < numRowsA; i++)
        {
            response.ResultRows.Add(new Row { Values = { result.GetRow(i) } });
        }

        return Task.FromResult(response);
    }
}