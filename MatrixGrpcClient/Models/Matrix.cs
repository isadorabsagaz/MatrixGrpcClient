namespace MatrixGrpcClient.Models;

public class Matrix(int rows, int cols)
{
    public float[,] Data { get; } = new float[rows, cols];
    public int Rows => Data.GetLength(0);
    public int Columns => Data.GetLength(1);


    public float this[int i, int j]
    {
        get => Data[i, j];
        set => Data[i, j] = value;
    }
    
    public float[] GetRow(int row)
    {
        var result = new float[Columns];
        for (int j = 0; j < Columns; j++)
            result[j] = Data[row, j];
        return result;
    }

}