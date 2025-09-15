namespace MatrixGrpcClient.Models;

public class Matrix(float[,] data)
{
    public float[,] Data { get; } = data;
    public int Rows => Data.GetLength(0);
    public int Columns => Data.GetLength(1);

    public float this[int i, int j]
    {
        get => Data[i, j];
        set => Data[i, j] = value;
    }
}