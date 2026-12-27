using System;
using System.Collections.Generic;

public interface IMultiKeyDictionary<TValue> : ICollection<TValue> where TValue : class
{
    IMultiKeyDictionaryIndex<TKey, TValue> CreateIndex<TKey>(Func<TValue, TKey> keySelector, IEqualityComparer<TKey> comparer = null) where TKey : notnull;
}