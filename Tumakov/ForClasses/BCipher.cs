public class BCipher : ICipher
{
    private string original;
    public BCipher(string text)
    {
        original = text;
    }
    public string Encode()
    {
        string result = string.Empty;

        char[] alphabetLower = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя".ToCharArray();
        char[] alphabetUpper = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ".ToCharArray();

        foreach (char symbol in original)
        {
            if (symbol >= 'а' && symbol <= 'я')
            {
                int index = Array.IndexOf(alphabetLower, symbol);
                result += alphabetLower[alphabetLower.Length - 1 - index];
            }
            else if (symbol >= 'А' && symbol <= 'Я')
            {
                int index = Array.IndexOf(alphabetUpper, symbol);
                result += alphabetUpper[alphabetUpper.Length - 1 - index];
            }
            else
            {
                result += symbol;
            }
        }
        return result;
    }
    public string Decode()
    {
        return Encode();
    }
}
