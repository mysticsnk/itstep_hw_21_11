int[,] m1 = new int[2, 2];
Matrix.GenerateMatrix(ref m1);

int[,] m2 = new int[2, 2];
Matrix.GenerateMatrix(ref m2);

Console.WriteLine("Matrix 1:");
Matrix.PrintMatrix(m1);

Console.WriteLine("\nMatrix 2:");
Matrix.PrintMatrix(m2);

Console.WriteLine("\nAdd:");
Matrix.PrintMatrix(Matrix.AddMatrices(m1, m2));

Console.WriteLine("\nMultiply matrices:");
Matrix.PrintMatrix(Matrix.MultMatrices(m1, m2));

Console.WriteLine("\nMultiply matrix:");
Matrix.PrintMatrix(Matrix.MultMatrix(m1, 3));

public static class Matrix{
    public static int[,] MultMatrix(int[,] matrix, int number)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] *= number;
            }
        }

        return matrix;
    }

    public static int[,] AddMatrices(int[,] firstMatrix, int[,] secondMatrix)
    {
        int firstMatrixSize = firstMatrix.GetLength(0);
        int secondMatrixSize = secondMatrix.GetLength(0);

        int maxSize = Math.Max(firstMatrixSize, secondMatrixSize);

        int[,] resultMatrix = new int[maxSize, maxSize];
        for (int i = 0; i < maxSize; i++)
        {
            for (int j = 0; j < maxSize; j++)
            {
                int firstMatrixElement = i < firstMatrixSize && j < firstMatrixSize ? firstMatrix[i, j] : 0;
                int secondMatrixElement = i < secondMatrixSize && j < secondMatrixSize ? secondMatrix[i, j] : 0;
                resultMatrix[i, j] = firstMatrixElement + secondMatrixElement;
            }
        }

        return resultMatrix;
    }

    public static int[,] MultMatrices(int[,] firstMatrix, int[,] secondMatrix)
    {
        int firstMatrixSize = firstMatrix.GetLength(0);
        int secondMatrixSize = secondMatrix.GetLength(0);

        int maxSize = Math.Max(firstMatrixSize, secondMatrixSize);

        int[,] resultMatrix = new int[maxSize, maxSize];
        for (int i = 0; i < maxSize; i++)
        {
            for (int j = 0; j < maxSize; j++)
            {
                int firstMatrixElement = i < firstMatrixSize && j < firstMatrixSize ? firstMatrix[i, j] : 0;
                int secondMatrixElement = i < secondMatrixSize && j < secondMatrixSize ? secondMatrix[i, j] : 0;
                resultMatrix[i, j] = firstMatrixElement * secondMatrixElement;
            }
        }

        return resultMatrix;
    }

    public static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }

            Console.WriteLine();
        }
    }

    public static void GenerateMatrix(ref int[,] matrix)
    {
        Random rand = new Random();
        for (int i = 0; i < matrix.GetLength(0); i++)
        for (int j = 0; j < matrix.GetLength(1); j++)
            matrix[i, j] = rand.Next(0, 10);
    }
}
