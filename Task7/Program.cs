using System.Text;

string punctuations = ".,!?:;";

string FilterText(string text, string filteredWord, ref int counter)
{
    var newText = new StringBuilder(CoolUtils.FormatText(text)); // Мухаха самореклама
    filteredWord = filteredWord.ToLower();
    int filteredWordLength = filteredWord.Length;
    
    string[] words = text.Split(' ');
    
    for (int i = 0; i < words.Length; i++)
    {
        string cleanedWord = words[i].Trim(punctuations.ToCharArray()).ToLower();
        if (cleanedWord == filteredWord)
        {
            int startIndex = newText.ToString().IndexOf(words[i]); // Тут я первів у стрінг бо StringBuilder дурачок у нього немає метода IndexOf
            
            newText.Remove(startIndex, filteredWordLength);
            newText.Insert(startIndex, new string('*', filteredWordLength));
            
            counter++;
        }
    }

    return newText.ToString();
}

string unfilteredText = "I hate naggers. You hate naggers too.Naggers";
Console.WriteLine(unfilteredText);
int filterCounter = 0;
string filteredText = FilterText(unfilteredText, "naggers", ref filterCounter);
Console.WriteLine(filteredText);
Console.WriteLine($"There were {filterCounter} words filtered.");