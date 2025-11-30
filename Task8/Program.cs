Console.WriteLine("Enter your text: ");
string text =  Console.ReadLine();

Console.WriteLine("Enter the cipher key: ");
int cipherKey = int.Parse(Console.ReadLine());

string cipheredText = Ceasar.CeasarCipher(text, cipherKey);
Console.WriteLine(cipheredText);