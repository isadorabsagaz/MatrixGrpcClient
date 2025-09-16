using Grpc.Core;
using MatrixGrpcServer;
using MatrixGrpcClient.Models;

namespace MatrixGrpcClient.Services;

public class MatrixWorkerService : MatrixWorker.MatrixWorkerBase
{
    public override Task<MultiplyBlockResponse> MultiplyBlock(MultiplyBlockRequest request, ServerCallContext context)
    {
        int numRowsA = request.RowsA.Count;
        int numRowsB = request.RowsB.Count;
        int numColsA = request.RowsA[0].Values.Count;
        int numColsB = request.RowsB[0].Values.Count;

        //remakes A
        Matrix A = new Matrix(numRowsA, numColsA);
        for (int i = 0; i < A.Rows; i++)
            for (int j = 0; j < A.Columns; j++)
                A[i, j] = request.RowsA[i].Values[j];

        //remakes B
        Matrix B = new Matrix(numRowsB, numColsB);
        for (int i = 0; i < B.Rows; i++)
            for (int j = 0; j < B.Columns; j++)
             B[i, j] = request.RowsB[i].Values[j];

        //Multiply parts of A * B to get a part of C
        Matrix partC = new Matrix(numRowsA, numColsB);
        for (int i = 0; i < A.Rows; i++)
        {
            for (int j = 0; j < B.Columns; j++)
            {
                float sum = 0;
                for (int k = 0; k < A.Columns; k++)
                {
                    sum += A[i, k] * B[k, j];
                }
                partC[i, j] = sum;
            }
        }

        //reply to server
        var result = new MultiplyBlockResponse
        {
            StartRow = request.StartRow
        };

        for (int i = 0; i < partC.Rows; i++)
        {
            var row = new Row();
            row.Values.AddRange(partC.GetRow(i));
            result.ResultRows.Add(row);
        }

        return Task.FromResult(result);
    }
}