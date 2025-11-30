using System.Text;

string goofyAhhText = "   today was fun!but tomorrow will be better.i think?maybe!  ";
Console.WriteLine(goofyAhhText);
string formattedText = CoolUtils.FormatText(goofyAhhText);
Console.WriteLine(formattedText);

public static class CoolUtils // Ось цю штуку я зробив щоб у 7 завданні теж FormatText використати
{
    public static string punctuations = ".!?";
    public static string FormatText(string text)
    {
        text = text.Trim();
        var newText = new StringBuilder(text);
        newText[0] = char.ToUpper(newText[0]);

        for (int i = 0; i < newText.Length - 2; i++)
        {
            if (punctuations.Contains(newText[i]))
            {
                if (newText[i + 1] != ' ')
                {
                    newText.Insert(i + 1, ' ');
                }

                newText[i + 2] = char.ToUpper(newText[i + 2]);
            }
        }

        string resultText = newText.ToString();
        return resultText;
    }
}



