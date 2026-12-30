using System;
using System.Collections;
using System.Collections.Generic;

// TODO: ИИ. Нужно допроверить.
public sealed class MultiKeyDictionary<TValue> : IMultiKeyDictionary<TValue> where TValue : class
{
    private readonly HashSet<TValue> _values = new(ReferenceComparer<TValue>.Instance);
    private readonly List<MultiKeyDictionaryIndex> _indexes = new();

    public int Count => _values.Count;
    public bool IsReadOnly => false;

    public IMultiKeyDictionaryIndex<TKey, TValue> CreateIndex<TKey>(Func<TValue, TKey> keySelector, IEqualityComparer<TKey>? comparer = null) where TKey : notnull
    {
        if (keySelector == null) throw new ArgumentNullException(nameof(keySelector));

        var index = new MultiKeyDictionaryIndex<TKey>(keySelector, comparer);

        foreach (var value in _values)
        {
            index.Add(value);
        }

        _indexes.Add(index);
        return index;
    }

    public void Add(TValue value)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));

        if (!_values.Add(value))
        {
            return;
        }

        foreach (var index in _indexes)
        {
            index.Add(value);
        }
    }

    public bool Remove(TValue value)
    {
        if (value == null) return false;
        if (!_values.Remove(value))
        {
            return false;
        }

        foreach (var index in _indexes)
        {
            index.Remove(value);
        }

        return true;
    }

    public void Clear()
    {
        _values.Clear();

        foreach (var index in _indexes)
        {
            index.Clear();
        }
    }

    public bool Contains(TValue value)
    {
        if (value == null)
        {
            return false;
        }

        return _values.Contains(value);
    }

    public void CopyTo(TValue[] array, int arrayIndex)
    {
        if (array == null) throw new ArgumentNullException(nameof(array));
        if (arrayIndex < 0) throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        if (array.Length - arrayIndex < _values.Count)
        {
            throw new ArgumentException("Destination array is not long enough.");
        }

        _values.CopyTo(array, arrayIndex);
    }

    public IEnumerator<TValue> GetEnumerator()
    {
        return _values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #region Внутренние классы

    private abstract class MultiKeyDictionaryIndex
    {
        internal abstract void Add(TValue value);
        internal abstract void Remove(TValue value);
        internal abstract void Clear();
    }

    private sealed class MultiKeyDictionaryIndex<TKey> : MultiKeyDictionaryIndex, IMultiKeyDictionaryIndex<TKey, TValue> where TKey : notnull
    {
        private readonly Func<TValue, TKey> _keySelector;
        private readonly Dictionary<TKey, List<TValue>> _map;

        public MultiKeyDictionaryIndex(Func<TValue, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
        {
            _keySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
            _map = new Dictionary<TKey, List<TValue>>(comparer);
        }

        public IReadOnlyCollection<TValue> this[TKey key]
        {
            get
            {
                if (key == null) throw new ArgumentNullException(nameof(key));

                if (_map.TryGetValue(key, out var list))
                {
                    return list;
                }
                else
                {
                    return Array.Empty<TValue>();
                }
            }
        }

        internal override void Add(TValue value)
        {
            var key = _keySelector(value) ?? throw new InvalidOperationException("Key selector returned null.");

            if (!_map.TryGetValue(key, out var list))
            {
                list = new List<TValue>();
                _map[key] = list;
            }

            list.Add(value);
        }

        internal override void Remove(TValue value)
        {
            var key = _keySelector(value);
            if (key == null)
            {
                return;
            }

            if (!_map.TryGetValue(key, out var list))
            {
                return;
            }

            for (var i = 0; i < list.Count; i++)
            {
                if (ReferenceEquals(list[i], value))
                {
                    list.RemoveAt(i);
                    break;
                }
            }

            if (list.Count == 0)
            {
                _map.Remove(key);
            }
        }

        internal override void Clear()
        {
            _map.Clear();
        }
    }

    #endregion
}