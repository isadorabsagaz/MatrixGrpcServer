namespace MatrixGrpcServer.Models;

public class MatrixData(Matrix a, Matrix b)
{
    public Matrix A { get; } = a;
    public Matrix B { get; } = b;
}