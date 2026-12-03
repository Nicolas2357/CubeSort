using System.Globalization;

namespace CubeSort.Core;

public static class DataParser
{
    private static readonly char[] Separators = [' ', '\t', '\r', '\n', ',', ';'];
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static Array Parse(string text, DataKind kind)
    {
        ArgumentNullException.ThrowIfNull(text);
        string[] tokens = text.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
        return kind switch
        {
            DataKind.Int => Convert(tokens, t => int.Parse(t, NumberStyles.Integer, Inv)),
            DataKind.Double => Convert(tokens, t => double.Parse(t, NumberStyles.Float, Inv)),
            DataKind.Decimal => Convert(tokens, t => decimal.Parse(t, NumberStyles.Number, Inv)),
            DataKind.Char => string.Concat(tokens).ToCharArray(),
            DataKind.String => tokens,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    public static string Format(object? value) => value switch
    {
        null => "",
        IFormattable f => f.ToString(null, Inv),
        _ => value.ToString() ?? ""
    };

    private static T[] Convert<T>(string[] tokens, Func<string, T> parse)
    {
        var result = new T[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            try
            {
                result[i] = parse(tokens[i]);
            }
            catch (Exception ex) when (ex is FormatException or OverflowException)
            {
                throw new FormatException($"Valor inválido en la posición {i + 1}: \"{tokens[i]}\".", ex);
            }
        }
        return result;
    }
}
