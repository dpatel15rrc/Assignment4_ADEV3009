/*
 * Name: Dharmi Patel
 * Program: Business Information Technology
 * Course: ADEV-3009 Data Structures and Algorithms
 * Created: 2025-04-11
 * Updated: 
 */

namespace TestLibrary
{
    /// <summary>
    /// Entry Class.
    /// </summary>
    /// <typeparam name="K"> Generic which will represent StringKey. </typeparam>
    /// <typeparam name="V"> Generic which will represent Item. </typeparam>
    public class Entry<K, V>
    {
        public K Key { get; }
        public V Value { get; }

        /// <summary>
        /// Constructor for initializing the Key and Value.
        /// </summary>
        /// <param name="key"> key property value. </param>
        /// <param name="value"> value property value. </param>
        public Entry(K key, V value)
        {
            Key = key;
            Value = value;
        }

        /// <summary>
        /// Prints out the string with the key and respective value.
        /// </summary>
        /// <returns> adjusted string.</returns>
        public override string ToString()
        {
            return $"[{Key} : {Value}]";
        }

    }
}
