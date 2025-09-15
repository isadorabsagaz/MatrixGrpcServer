using System.Globalization;
using MatrixGrpcServer.Models;

namespace MatrixGrpcServer.IO;

public abstract class Reader
{
    public static Matrix ReadMatrix(string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        string[] firstRow = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        int numRows = lines.Length;
        int numColumns = firstRow.Length;
        
        var data = new float[numRows, numColumns];

        for (int i = 0; i < numRows; i++)
        {
            string[] row = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < numColumns; j++)
            {
                data[i, j] = float.Parse(row[j], CultureInfo.InvariantCulture);
            }
        }
        return new Matrix(data);
    }
}