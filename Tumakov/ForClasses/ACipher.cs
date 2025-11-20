public class ACipher : ICipher
{
    private string original;

    public ACipher(string text)
    {
        original = text;
    }
    public string Encode()
    {
        string result = string.Empty;
        foreach (char symbol in original)
        {
            if (symbol >= 'а' && symbol <= 'я')
                result += (symbol == 'я') ? 'а' : (char)(symbol + 1);
            else if (symbol >= 'А' && symbol <= 'Я')
                result += (symbol == 'Я') ? 'А' : (char)(symbol + 1);
            else
                result += symbol;
        }
        return result;
    }
    public string Decode()
    {
        string result = string.Empty;

        foreach (char symbol in original)
        {
            if (symbol >= 'а' && symbol <= 'я')
                result += (symbol == 'а') ? 'я' : (char)(symbol - 1);
            else if (symbol >= 'А' && symbol <= 'Я')
                result += (symbol == 'А') ? 'Я' : (char)(symbol - 1);
            else
                result += symbol;
        }
        return result;
    }
}
