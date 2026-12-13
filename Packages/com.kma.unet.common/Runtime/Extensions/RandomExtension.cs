using System;
using System.Collections.Generic;

// ИИ
public static class RandomExtension
{
    private static readonly Random _random = new(DateTime.Now.Ticks.GetHashCode());

    /// <summary>
    /// Возвращает случайный элемент из последовательности.
    /// Для IEnumerable делает полный проход (O(n)).
    /// </summary>
    public static T RandomElement<T>(this IEnumerable<T> source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));

        // Оптимизация: если это IReadOnlyList — используем быстрый путь
        if (source is IReadOnlyList<T> list)
            return list.RandomElement();

        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
            throw new InvalidOperationException("Sequence contains no elements.");

        T result = enumerator.Current;
        int index = 1;

        while (enumerator.MoveNext())
        {
            index++;
            // Reservoir sampling: вероятность заменить = 1/index
            if (_random.Next(index) == 0)
                result = enumerator.Current;
        }

        return result;
    }

    /// <summary>
    /// Возвращает случайный элемент из списка. O(1).
    /// </summary>
    public static T RandomElement<T>(this IReadOnlyList<T> source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (source.Count == 0)
            throw new InvalidOperationException("List contains no elements.");

        return source[_random.Next(source.Count)];
    }

    /// <summary>
    /// Возвращает count случайных уникальных элементов.
    /// Для IEnumerable сначала материализует в список.
    /// </summary>
    public static IReadOnlyList<T> RandomElements<T>(this IEnumerable<T> source, int count)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

        if (source is IReadOnlyList<T> list)
            return list.RandomElements(count);

        // Материализуем, т.к. нужно знать размер и иметь доступ по индексу
        var temp = source as List<T> ?? new List<T>(source);
        return RandomElementsInternal(temp, count);
    }

    /// <summary>
    /// Возвращает count случайных уникальных элементов из списка.
    /// </summary>
    public static IReadOnlyList<T> RandomElements<T>(this IReadOnlyList<T> source, int count)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

        return RandomElementsInternal(source, count);
    }

    private static IReadOnlyList<T> RandomElementsInternal<T>(IReadOnlyList<T> source, int count)
    {
        if (count == 0 || source.Count == 0)
            return Array.Empty<T>();

        if (count >= source.Count)
        {
            // Возвращаем копию всего списка в случайном порядке
            var result = new T[source.Count];
            for (int i = 0; i < source.Count; i++)
                result[i] = source[i];

            // Fisher–Yates shuffle
            for (int i = result.Length - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (result[i], result[j]) = (result[j], result[i]);
            }
            return result;
        }

        // Выбираем count уникальных индексов
        var indices = new int[source.Count];
        for (int i = 0; i < indices.Length; i++)
            indices[i] = i;

        // Частичный Fisher–Yates: перемешиваем только первые count позиций
        for (int i = 0; i < count; i++)
        {
            int j = _random.Next(i, source.Count);
            (indices[i], indices[j]) = (indices[j], indices[i]);
        }

        var selected = new T[count];
        for (int i = 0; i < count; i++)
            selected[i] = source[indices[i]];

        return selected;
    }
}