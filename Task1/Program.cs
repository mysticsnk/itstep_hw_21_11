int[] A = new int[5];

for (int i = 0; i < A.Length; i++)
{
    Console.WriteLine("Enter array A number: ");
    A[i] = Convert.ToInt32(Console.ReadLine());
}

Random rand = new Random();

double[,] B = new double[3, 4];

for (int row = 0; row < 3; row++)
{
    for (int col = 0; col < 4; col++)
    {
        B[row, col] = Math.Round((rand.Next(0, 100) + rand.NextDouble()), 2);
        Console.Write(B[row, col] + " ");
    }
    Console.WriteLine();
}

double max = A[0];
double min = A[0];

double totalSum = 0;
double totalMult = 1;

double evenSumA = 0;
double oddSumB = 0;

foreach (int num in A)
{
    if (num > max) { max = num; }
    if (num < min) { min = num; }
    
    totalSum += num;
    totalMult *= num;
    
    if (num % 2 == 0) { evenSumA += num; }
}

for (int row = 0; row < 3; row++)
{
    for (int col = 0; col < 4; col++)
    {
        if (B[row, col] > max) { max = B[row, col]; }
        if (B[row, col] < min) { min = B[row, col]; }
        
        totalSum += B[row, col];
        totalMult *= B[row, col];

        if (col % 2 == 1)
        {
            oddSumB += B[row, col];
        }
    }
}

Console.WriteLine($"The biggest number is: {max}");
Console.WriteLine($"The smallest number is: {min}");
Console.WriteLine($"The total sum is: {totalSum}");
Console.WriteLine($"The total mult is: {totalMult}");
Console.WriteLine($"The sum of even elements in A is: {evenSumA}");
Console.WriteLine($"The sum of odd columns in B is: {oddSumB}");
