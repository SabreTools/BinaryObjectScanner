namespace BinaryObjectScanner.Data
{
    /// <summary>
    /// Represents a mapping from checker to detected protection
    /// </summary>
#if NET20 || NET35
    internal class CheckDictionary<TKey> : System.Collections.Generic.Dictionary<TKey, string> where TKey : notnull
#else
    internal class CheckDictionary<TKey> : System.Collections.Concurrent.ConcurrentDictionary<TKey, string> where TKey : notnull
#endif
    {
        /// <inheritdoc cref="System.Collections.Generic.Dictionary{TKey, TValue}.Add(TKey, TValue)"/>
        /// <remarks>Handles the proper Add implementation</remarks>
        public void Append(TKey key, string? value)
        {
            if (value is null || value.Trim().Length == 0)
                return;

#if NET20 || NET35
            this[key] = value;
#else
            TryAdd(key, value);
#endif
        }
    }
}
