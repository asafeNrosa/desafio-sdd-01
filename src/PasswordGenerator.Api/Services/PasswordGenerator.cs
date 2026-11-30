using System.Security.Cryptography;

namespace PasswordGenerator.Api.Services;

public class PasswordGenerator
{
    public const int DefaultLength = 16;
    public const int MinimumLength = 16;
    public const int MaximumLength = 64;

    private const string UppercaseCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowercaseCharacters = "abcdefghijklmnopqrstuvwxyz";
    private const string DigitCharacters = "0123456789";
    private const string SpecialCharacters = "!@#$%^&*()-_=+[]{};:,.?";
    private const string AllCharacters =
        UppercaseCharacters + LowercaseCharacters + DigitCharacters + SpecialCharacters;

    public string Generate(int? length = null)
    {
        var passwordLength = length ?? DefaultLength;

        if (passwordLength is < MinimumLength or > MaximumLength)
            throw new ArgumentOutOfRangeException(
                nameof(length),
                $"O tamanho da senha deve estar entre {MinimumLength} e {MaximumLength}.");

        var password = new char[passwordLength];
        var characterIndex = 0;

        CopyRandomCharacter(password, ref characterIndex, UppercaseCharacters);
        CopyRandomCharacter(password, ref characterIndex, LowercaseCharacters);
        CopyRandomCharacter(password, ref characterIndex, DigitCharacters);
        CopyRandomCharacter(password, ref characterIndex, SpecialCharacters);

        while (characterIndex < password.Length)
        {
            CopyRandomCharacter(password, ref characterIndex, AllCharacters);
        }

        Shuffle(password);
        return new string(password);
    }

    private static void CopyRandomCharacter(char[] password, ref int characterIndex, string characters)
    {
        password[characterIndex++] = characters[RandomNumberGenerator.GetInt32(characters.Length)];
    }

    private static void Shuffle(char[] password)
    {
        for (var index = password.Length - 1; index > 0; index--)
        {
            var randomIndex = RandomNumberGenerator.GetInt32(index + 1);
            (password[index], password[randomIndex]) = (password[randomIndex], password[index]);
        }
    }
}
