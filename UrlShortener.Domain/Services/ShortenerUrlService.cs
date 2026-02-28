namespace UrlShortener.Domain.Services;

public class ShortenerUrlService(ICheckExistingShortUrl _checkExistingShortUrl):IShortenerUrlService
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";
    private readonly Random _random = new();

    public async Task<string> GenerateUniqueCode(int lenght)
    {
        var codeChars = new char[lenght];
        while (true)
        {
            for (int i = 0; i < lenght; i++)
            {
                int randomIndex = _random.Next(Alphabet.Length - 1);

                codeChars[i] = Alphabet[randomIndex];
            }

            var code = new string(codeChars);

            if (!HasSequence(code))
            {
                if (!await _checkExistingShortUrl.ShortUrlExists(code))
                    return code;
            }
        }
    }

    private bool HasSequence(string input, int minLength = 3)
    {
        int count = 1;

        for (int i = 0; i < input.Length - 1; i++)
        {
            if (input[i + 1] == input[i] + 1 || input[i + 1] == input[i])
            {
                count++;
                if (count >= minLength) return true;
            }
            else
            {
                count = 1; 
            }
        }

        return false;
    }
}
