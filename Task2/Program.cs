const int matrixSize = 5;

int[,]  matrix = new int[matrixSize, matrixSize];

Random rand = new Random();
for (int row = 0; row < matrixSize; row++)
{
    for (int col = 0; col < matrixSize; col++)
    {
        matrix[row, col] = rand.Next(-100, 100);
        Console.Write($"{matrix[row, col]} ");
    }
    Console.WriteLine();
}

int min = matrix[0, 0];
int beginRow = 0;
int beginCol = 0;

int max = matrix[0, 0];
int lastRow = 0;
int lastCol = 0;

for (int row = 0; row < matrixSize; row++)
{
    for (int col = 0; col < matrixSize; col++)
    {
        if (matrix[row, col] > max)
        {
            max = matrix[row, col];
            beginRow = row;
            beginCol = col;
        }

        if (matrix[row, col] < min)
        {
            min = matrix[row, col];
            lastRow = row;
            lastCol = col;
        }
    }
}

if (lastRow * matrixSize + lastCol < beginRow * matrixSize + beginCol)
{
    int tempRow = lastRow;
    int tempCol = lastCol;
    lastRow = beginRow;
    lastCol = beginCol;
    beginRow = tempRow;
    beginCol = tempCol;
}

int sum = 0;

for (int row = beginRow; row <= lastRow; row++)
{
    int startCol = row == beginRow ? beginCol : 0;
    int endCol = row == lastRow ? lastCol : matrixSize - 1;

    for (int col = startCol; col <= endCol; col++)
    {
        sum += matrix[row, col];
    }
}
Console.WriteLine($"The max is {max}");
Console.WriteLine($"The min is {min}");
Console.WriteLine($"The sum is {sum}");