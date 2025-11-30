int doOperation(string operation)
{
    string clearOperation = operation.Replace(" ", "");
    
    int[] numbers = clearOperation.Split('+', '-').Select(int.Parse).ToArray();

    List<char> operands = new List<char>();
    // Я не хотів перехожити на чорну сторону але життя змусило мене
    
    foreach(char c in clearOperation)
        if (c == '+' || c == '-') 
            operands.Add(c);

    int result = numbers[0];
    for (int i = 0; i < operands.Count(); i++)
    {
        if (operands[i] == '+') result += numbers[i + 1];
        if (operands[i] == '-') result -= numbers[i + 1];
    }
    
    return result;
}

string operation = Console.ReadLine();
int result = doOperation(operation);
Console.WriteLine(result);