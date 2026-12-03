namespace CubeSort.Core;

public static class DataGenerator
{
    public const int DefaultSeed = 12345;

    private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    public static int[] Ints(int n, DataScenario scenario, int seed = DefaultSeed)
        => Build(n, scenario, seed,
            r => r.Next(-1_000_000, 1_000_001),
            i => i * 2 - n);

    public static double[] Doubles(int n, DataScenario scenario, int seed = DefaultSeed)
        => Build(n, scenario, seed,
            r => Math.Round(r.NextDouble() * 2_000_000 - 1_000_000, 3),
            i => i * 0.5 - n / 4.0);

    public static decimal[] Decimals(int n, DataScenario scenario, int seed = DefaultSeed)
        => Build(n, scenario, seed,
            r => Math.Round((decimal)(r.NextDouble() * 2_000_000 - 1_000_000), 2),
            i => i * 0.25m);

    public static char[] Chars(int n, DataScenario scenario, int seed = DefaultSeed)
        => Build(n, scenario, seed,
            r => Letters[r.Next(Letters.Length)],
            i => Letters[(int)((long)i * Letters.Length / n)]);

    public static string[] Strings(int n, DataScenario scenario, int seed = DefaultSeed)
        => Build(n, scenario, seed, RandomWord, i => Base26(i, 5));

    public static Array Generate(DataKind kind, int n, DataScenario scenario, int seed = DefaultSeed) => kind switch
    {
        DataKind.Int => Ints(n, scenario, seed),
        DataKind.Double => Doubles(n, scenario, seed),
        DataKind.Decimal => Decimals(n, scenario, seed),
        DataKind.Char => Chars(n, scenario, seed),
        DataKind.String => Strings(n, scenario, seed),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    private static T[] Build<T>(int n, DataScenario scenario, int seed, Func<Random, T> random, Func<int, T> ordered)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        var data = new T[n];

        if (scenario == DataScenario.Aleatorio)
        {
            var rng = new Random(seed);
            for (int i = 0; i < n; i++) data[i] = random(rng);
            return data;
        }

        for (int i = 0; i < n; i++)
        {
            int index = scenario == DataScenario.Ordenado ? i : n - 1 - i;
            data[index] = ordered(i);
        }
        return data;
    }

    private static string RandomWord(Random rng)
    {
        Span<char> buffer = stackalloc char[8];
        int length = rng.Next(3, 9);
        for (int i = 0; i < length; i++) buffer[i] = (char)('a' + rng.Next(26));
        return new string(buffer[..length]);
    }

    private static string Base26(int value, int width)
    {
        Span<char> buffer = stackalloc char[width];
        for (int i = width - 1; i >= 0; i--)
        {
            buffer[i] = (char)('a' + value % 26);
            value /= 26;
        }
        return new string(buffer);
    }
}
