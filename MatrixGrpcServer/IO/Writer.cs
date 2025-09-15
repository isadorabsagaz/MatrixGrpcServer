using System.Globalization;
using MatrixGrpcServer.Models;

namespace MatrixGrpcServer.IO;

public class Writer
{
    public static void WriteMatrix(Matrix matrix, string filename)
    {
        using var writer = new StreamWriter(filename);

        for (int i = 0; i < matrix.Rows; i++)
        {
            string[] row = new string[matrix.Columns];
            for (int j = 0; j < matrix.Columns; j++)
            {
                row[j] = matrix[i, j].ToString("F4", CultureInfo.InvariantCulture);
            }
            writer.WriteLine(string.Join(" ", row));
        }
    }
}