namespace AdventOfCode.Common;

public static class Combinatorics
{
    public static IEnumerable<T[]> CartesianProduct<T>(T[] values)
        => CartesianProduct(values, values.Length);

    public static IEnumerable<T[]> CartesianProduct<T>(T[] values, int count)
    {
        if (count <= 0)
        {
            yield break;
        }

        var indices = new int[count];
        while (true)
        {
            var result = new T[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = values[indices[i]];
            }

            yield return result;

            var ix = count - 1;
            while (ix >= 0 && indices[ix] == values.Length - 1)
            {
                ix--;
            }

            if (ix < 0)
            {
                yield break;
            }

            indices[ix]++;
            for (var i = ix + 1; i < count; i++)
            {
                indices[i] = 0;
            }
        }
    }

    public static IEnumerable<T[]> Combinations<T>(T[] values, int count)
    {
        if (count > values.Length)
        {
            yield break;
        }

        var ixs = new int[count];
        for (var ix = 0; ix < count; ix++)
        {
            ixs[ix] = ix;
        }

        while (true)
        {
            var combination = new T[count];
            for (var ix = 0; ix < count; ix++)
            {
                combination[ix] = values[ixs[ix]];
            }

            yield return combination;

            var ix2 = count - 1;
            while (ix2 >= 0 && ixs[ix2] == values.Length - count + ix2)
            {
                ix2--;
            }

            if (ix2 < 0)
            {
                yield break;
            }

            ixs[ix2]++;
            for (var ix3 = ix2 + 1; ix3 < count; ix3++)
            {
                ixs[ix3] = ixs[ix3 - 1] + 1;
            }
        }
    }

    public static IEnumerable<(T First, T Second)> Pairs<T>(T[] values)
    {
        for (var first = 0; first < values.Length; first++)
        {
            for (var second = first + 1; second < values.Length; second++)
            {
                yield return (values[first], values[second]);
            }
        }
    }

    public static IEnumerable<T[]> MultiCombinations<T>(T[] values)
        => MultiCombinations(values, values.Length);

    public static IEnumerable<T[]> MultiCombinations<T>(T[] values, int count)
    {
        if (count <= 0 || values.Length == 0)
        {
            yield break;
        }

        var indices = new int[count];
        while (true)
        {
            var result = new T[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = values[indices[i]];
            }

            yield return result;

            var ix = count - 1;
            while (ix >= 0 && indices[ix] == values.Length - 1)
            {
                ix--;
            }

            if (ix < 0)
            {
                yield break;
            }

            var newValue = indices[ix] + 1;
            for (var i = ix; i < count; i++)
            {
                indices[i] = newValue;
            }
        }
    }

    public static IEnumerable<int[]> Partitions(int value)
    {
        if (value == 0)
        {
            yield return [];
            yield break;
        }

        yield return [value];

        for (var ix = value - 1; ix >= 1; ix--)
        {
            foreach (var rest in Partitions(value - ix))
            {
                if (rest.Length > 0 && ix < rest[0])
                {
                    continue;
                }

                var result = new int[rest.Length + 1];
                result[0] = ix;
                Array.Copy(rest, 0, result, 1, rest.Length);
                yield return result;
            }
        }
    }

    public static IEnumerable<int[]> Partitions(int value, int count)
    {
        if (count < 1 || value < count)
        {
            yield break;
        }

        if (count == 1)
        {
            yield return [value];
            yield break;
        }

        for (var ix = value - count + 1; ix >= 1; ix--)
        {
            foreach (var rest in Partitions(value - ix, count - 1))
            {
                if (rest.Length > 0 && ix < rest[0])
                {
                    continue;
                }

                var result = new int[count];
                result[0] = ix;
                Array.Copy(rest, 0, result, 1, rest.Length);
                yield return result;
            }
        }
    }

    public static IEnumerable<int[]> WeakCompositions(int total, int parts)
    {
        if (parts == 1)
        {
            yield return [total];
            yield break;
        }

        for (var ix = 0; ix <= total; ix++)
        {
            foreach (var rest in WeakCompositions(total - ix, parts - 1))
            {
                var result = new int[parts];
                result[0] = ix;
                Array.Copy(rest, 0, result, 1, rest.Length);

                yield return result;
            }
        }
    }

    public static IEnumerable<T[]> Permutations<T>(T[] values)
        => Permutations(values, values.Length);

    public static IEnumerable<T[]> Permutations<T>(T[] values, int count)
    {
        if (count < 0 || count > values.Length)
        {
            yield break;
        }

        var used = new bool[values.Length];
        var current = new T[count];

        foreach (var permutation in PermutationsRecursive(values, count, used, current, 0))
        {
            yield return permutation;
        }
    }

    private static IEnumerable<T[]> PermutationsRecursive<T>(T[] values, int count, bool[] used, T[] current, int depth)
    {
        if (depth == count)
        {
            yield return (T[])current.Clone();
            yield break;
        }

        for (var ix = 0; ix < values.Length; ix++)
        {
            if (used[ix])
            {
                continue;
            }

            used[ix] = true;
            current[depth] = values[ix];

            foreach (var perm in PermutationsRecursive(values, count, used, current, depth + 1))
            {
                yield return perm;
            }

            used[ix] = false;
        }
    }
}
