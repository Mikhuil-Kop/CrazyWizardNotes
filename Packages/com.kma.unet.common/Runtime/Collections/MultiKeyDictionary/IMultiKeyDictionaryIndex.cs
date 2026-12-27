using System.Collections.Generic;

public interface IMultiKeyDictionaryIndex<TKey, TValue>
{
    IReadOnlyCollection<TValue> this[TKey key] { get; }
}