namespace CubeSort.Core;

public static class SortValidator
{
    public static bool IsSorted<T>(T[] data, Comparison<T> comparison, SortDirection direction)
    {
        var comparer = new CountingComparer<T>(comparison, direction);
        for (int i = 1; i < data.Length; i++)
        {
            if (comparer.Compare(data[i - 1], data[i]) > 0) return false;
        }
        return true;
    }

    public static bool MatchesReference<T>(T[] original, T[] sorted, Comparison<T> comparison, SortDirection direction)
    {
        if (original.Length != sorted.Length) return false;

        var reference = (T[])original.Clone();
        var comparer = new CountingComparer<T>(comparison, direction);
        Array.Sort(reference, comparer);

        for (int i = 0; i < reference.Length; i++)
        {
            if (comparison(reference[i], sorted[i]) != 0) return false;
        }
        return true;
    }

    public static bool IsStable(int n = 10_000, int seed = DataGenerator.DefaultSeed)
    {
        var rng = new Random(seed);
        var items = new (int Key, int Index)[n];
        for (int i = 0; i < n; i++) items[i] = (rng.Next(50), i);

        foreach (var direction in new[] { SortDirection.Ascendente, SortDirection.Descendente })
        {
            var result = CubeSorter.Sort(items, static (a, b) => a.Key.CompareTo(b.Key), direction).Sorted;
            for (int i = 1; i < result.Length; i++)
            {
                if (result[i - 1].Key == result[i].Key && result[i - 1].Index > result[i].Index) return false;
            }
        }
        return true;
    }
}
