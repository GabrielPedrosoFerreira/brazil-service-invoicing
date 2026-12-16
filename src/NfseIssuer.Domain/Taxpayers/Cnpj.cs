using System.Diagnostics.CodeAnalysis;

namespace NfseIssuer.Domain.Taxpayers;

/// <summary>
/// Brazilian company registration number (CNPJ).
/// Supports both the legacy numeric format and the alphanumeric format
/// introduced by the Brazilian Federal Revenue Service (Receita Federal) from July 2026.
/// </summary>
/// <remarks>
/// The first 12 characters may be digits or uppercase letters; the last 2 are numeric check digits.
/// Each character is converted to its ASCII code minus 48, which keeps digits unchanged
/// and makes the modulo-11 algorithm work for letters as well.
/// </remarks>
public sealed record Cnpj
{
    private const int Length = 14;
    private const int BaseLength = 12;
    private static readonly int[] FirstCheckDigitWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] SecondCheckDigitWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    private Cnpj(string value) => Value = value;

    /// <summary>Unformatted, uppercase value (14 characters).</summary>
    public string Value { get; }

    /// <summary>Value formatted as XX.XXX.XXX/XXXX-XX.</summary>
    public string Formatted =>
        $"{Value[..2]}.{Value[2..5]}.{Value[5..8]}/{Value[8..12]}-{Value[12..]}";

    public static Cnpj Parse(string? input) =>
        TryParse(input, out var cnpj)
            ? cnpj
            : throw new FormatException($"'{input}' is not a valid CNPJ.");

    public static bool TryParse(string? input, [NotNullWhen(true)] out Cnpj? cnpj)
    {
        cnpj = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var normalized = Normalize(input);

        if (!HasValidLayout(normalized) || HasAllCharactersEqual(normalized))
        {
            return false;
        }

        var firstCheckDigit = CalculateCheckDigit(normalized.AsSpan(0, BaseLength), FirstCheckDigitWeights);
        var secondCheckDigit = CalculateCheckDigit(normalized.AsSpan(0, BaseLength + 1), SecondCheckDigitWeights);

        if (normalized[12] - '0' != firstCheckDigit || normalized[13] - '0' != secondCheckDigit)
        {
            return false;
        }

        cnpj = new Cnpj(normalized);
        return true;
    }

    public override string ToString() => Formatted;

    private static string Normalize(string input) =>
        new(input.Where(character => character is not ('.' or '/' or '-' or ' '))
                 .Select(char.ToUpperInvariant)
                 .ToArray());

    private static bool HasValidLayout(string value) =>
        value.Length == Length
        && value[..BaseLength].All(character => char.IsAsciiDigit(character) || char.IsAsciiLetterUpper(character))
        && value[BaseLength..].All(char.IsAsciiDigit);

    private static bool HasAllCharactersEqual(string value) =>
        value.All(character => character == value[0]);

    private static int CalculateCheckDigit(ReadOnlySpan<char> characters, int[] weights)
    {
        var sum = 0;

        for (var index = 0; index < characters.Length; index++)
        {
            sum += (characters[index] - '0') * weights[index];
        }

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
