string text = "Hello";
Console.WriteLine(text);
string cipheredText = Ceasar.CeasarCipher(text, 2);
Console.WriteLine(cipheredText);
string decipheredText = Ceasar.CeasarDecipher(cipheredText, 1);
Console.WriteLine(decipheredText);
decipheredText = Ceasar.CeasarDecipher(decipheredText, 1);
Console.WriteLine(decipheredText);

public static class Ceasar {
    
    public static string alphabet = "abcdefghijklmnopqrstuvwxyz";
    public static int alphabetLength = alphabet.Length;
    
    public static string CeasarCipher(string text, int step)
    {
        char[] arrText = text.ToCharArray();

        for (int i = 0; i < arrText.Length; i++)
        {
            char c = arrText[i];
            int index = alphabet.IndexOf(char.ToLower(c));
            char newC = alphabet[(index + step) % alphabetLength];

            if (char.IsUpper(c)) newC = char.ToUpper(newC);

            arrText[i] = newC;
        }

        string resultText = new string(arrText);
        return resultText;
    }

    public static string CeasarDecipher(string text, int step)
    {
        char[] arrText = text.ToCharArray();

        for (int i = 0; i < arrText.Length; i++)
        {
            char c = arrText[i];
            int index = alphabet.IndexOf(char.ToLower(c));
            char newC = alphabet[(index - step) % alphabetLength];

            if (char.IsUpper(c)) newC = char.ToUpper(newC);

            arrText[i] = newC;
        }

        string resultText = new string(arrText);
        return resultText;
    }
}

