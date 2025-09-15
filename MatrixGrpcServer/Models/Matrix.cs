namespace MatrixGrpcServer.Models;

public class Matrix
{
    public float[,] Data { get; }
    public int Rows => Data.GetLength(0);
    public int Columns => Data.GetLength(1);

    public Matrix(int rows, int cols)
    {
        Data = new float[rows, cols];
    }
    
    public Matrix(float[,] data)
    {
        Data = data;
    }
    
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
    
    public void SetRow(int row, float[] values)
    {
        for (int j = 0; j < Columns; j++)
            Data[row, j] = values[j];
    }
    
}