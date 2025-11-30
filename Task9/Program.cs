Console.WriteLine("Enter the amount of rows: ");
int firstDimension = int.Parse(Console.ReadLine());

Console.WriteLine("Enter the amount of columns: ");
int secondDimension = int.Parse(Console.ReadLine());

Console.WriteLine("Enter the mult value length: ");
int multValue =  int.Parse(Console.ReadLine());

int[,] matrix = new int[firstDimension, secondDimension];
Matrix.GenerateMatrix(ref matrix);
Matrix.PrintMatrix(matrix);
Matrix.PrintMatrix(Matrix.MultMatrix(matrix, multValue));