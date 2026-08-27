class Program
{
    static void Main()
    {
        var mm = new MatrixMultiplication();

        int[,] a = { { 3, 6, 7 }, { 5, 3, 5 }, { 6, 2, 9 } };
        int[,] b = { { 1, 2, 7 }, { 0, 9, 3 }, { 6, 0, 6 } };

        mm.PrintMatrix(a);
        Console.WriteLine("*");
        mm.PrintMatrix(b);
        Console.WriteLine("=");
        mm.PrintMatrix(mm.Multiply(a, b));
    }
}

class MatrixMultiplication
{
    public bool CanMultiply(int[,] a, int[,] b)
    {
        if (a == null || b == null)
            return false;
        return a.GetLength(1) == b.GetLength(0);
    } 

    public void PrintMatrix(int[,] matrix)
    {
        for(int y = 0; y < matrix.GetLength(0); y++)
        {
            for(int x = 0; x < matrix.GetLength(1); x++)
            {
                Console.Write($"{matrix[y,x],4}");
            }
            Console.WriteLine();
        }
    }

    public int[,] Multiply(int[,] matrixA, int[,] matrixB)
    {
        if (!CanMultiply(matrixA, matrixB))
            throw new ArgumentException("Number of columns in A must equal number of rows in B");

        
        int[,] res = new int[matrixA.GetLength(0), matrixB.GetLength(1)];
        for(int i = 0; i < res.GetLength(0); i++)
        {
            for(int j = 0; j < res.GetLength(1); j++)
            {
                for(int k = 0; k < matrixA.GetLength(1); k++)
                {
                    res[i, j]  += matrixA[i, k] * matrixB[k, j];
                }
            }
        }
        return res;
    
    }
}
