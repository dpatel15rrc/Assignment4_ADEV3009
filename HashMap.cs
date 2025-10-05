/*
 * Name: Dharmi Patel
 * Program: Business Information Technology
 * Course: ADEV-3009 Data Structures and Algorithms
 * Created: 2025-04-12
 * Updated: 
 */

using Newtonsoft.Json.Linq;
using System.Security.Cryptography;

namespace TestLibrary
{
    /// <summary>
    ///  HashMaps class.
    /// </summary>
    /// <typeparam name="K"> generic for Keys. </typeparam>
    /// <typeparam name="V"> generic for Values. </typeparam>
    public class HashMap<K, V>
    {
        private const int DEFAULT_CAPACITY = 11;
        private const double DEFAULT_LOAD_FACTOR = 0.75;

        public Entry<K, V>[] Table { get; private set; }
        private double loadFactor;
        private int threshold;

        public int Size { get; private set; }
        public int Placeholders { get; private set; }

        /// <summary>
        /// Constructor - initializes Table to default size and load factor to default size
        /// </summary>
        public HashMap() : this(DEFAULT_CAPACITY, DEFAULT_LOAD_FACTOR) { }

        /// <summary>
        /// Constructor - initializes Table to size passed and assigns load factor to default value.
        /// </summary>
        /// <param name="initialCapacity"> initial size for the table. </param>
        public HashMap(int initialCapacity) : this(initialCapacity, DEFAULT_LOAD_FACTOR) { }

        /// <summary>
        /// Constructor - initializes Table to size passed and assigns load factor to value passed.
        /// </summary>
        /// <param name="initialCapacity"> initial size for the table. </param>
        /// <param name="loadFactor"> load factor value for the table. </param>
        /// <exception cref="ArgumentException"></exception>
        public HashMap(int initialCapacity, double loadFactor)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Initial capacity must be > 0");

            if (loadFactor <= 0 || loadFactor >= 1)
                throw new ArgumentException("Load factor must be > 0 and < 1");

            this.loadFactor = loadFactor;
            Table = new Entry<K, V>[initialCapacity];
            Size = 0;
            Placeholders = 0;
            threshold = (int)(initialCapacity * loadFactor);
        }

        /// <summary>
        /// checks if the table us empty.
        /// </summary>
        /// <returns> Returns true if number of active entries in the array is 0. </returns>
        public bool IsEmpty() => Size == 0;

        /// <summary>
        /// Clears the Table array to nulls, sets size and placeholders to 0.
        /// </summary>
        public void Clear()
        {
            Table = new Entry<K, V>[Table.Length];
            Size = 0;
            Placeholders = 0;
        }

        /// <summary>
        /// Finds the starting point for search.
        /// </summary>
        /// <param name="key"> key value. </param>
        /// <returns> the hashcode for the given key, if found. </returns>
        private int FindStartingBucket(K key)
        {
            return Math.Abs(key.GetHashCode()) % Table.Length;
        }

        /// <summary>
        /// finds the first available location to place the supplied key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns> Returns the array index of the first null or matching entry key based on the provided K key argument. </returns>
        public int GetMatchingOrNextAvailableBucket(K key)
        {
            int currIndex = FindStartingBucket(key);
            int startIndex = currIndex;

            while (true)
            {
                Entry<K, V> entry = Table[currIndex];

                if (entry == null || key.Equals(entry.Key))
                    return currIndex;

                currIndex = (currIndex + 1) % Table.Length;

                if (currIndex == startIndex)
                    return -1; //loop complete and no match/empty bucket --> should not happen.
            }
        }

        /// <summary>
        /// Gets the Value associated with the passed Key.
        /// </summary>
        /// <param name="key"> the supplied Key. </param>
        /// <returns> the Entry’s value located at the array index found by using GetMatchingOrNextAvailableBucket() or default (V)</returns>
        public V Get(K key)
        {
            int index = GetMatchingOrNextAvailableBucket(key);

            if (IsIndexValid(index))
                return default(V);

            return Table[index].Value;
        }

        /// <summary>
        /// Attempts to add a new Entry<K, V> or update the value if it already exists.
        /// </summary>
        /// <param name="key"> key of the entry. </param>
        /// <param name="value"> value of the entry. </param>
        /// <returns> value of the old entry if replacing otherwise the default V. </returns>
        /// <exception cref="ArgumentNullException"> thrown if the key or value is null. </exception>
        public V Put(K key, V value)
        {
            if (key == null || value == null)
                throw new ArgumentNullException("Key and/or Value cannot be null.");

            int index = GetMatchingOrNextAvailableBucket(key);
            Entry<K, V> existing = Table[index];

            if (existing == null || existing.Value == null)
            {
                Table[index] = new Entry<K, V>(key, value);
                Size++;

                if (existing != null)
                    Placeholders--;
            }
            /*
            else if (existing.Value == null)
            {
                Table[index] = new Entry<K, V>(key, value);
                Size++;
                Placeholders--;
            }
            */
            else
            {
                V oldValue = existing.Value;
                Table[index] = new Entry<K, V>(key, value);
                return oldValue;
            }

            if (Size + Placeholders + 1 > threshold)
                ReHash();

            return default(V);
        }

        /// <summary>
        /// remove an Entry.
        /// </summary>
        /// <param name="key"> Key fro the entry to be removed.</param>
        /// <returns> value of the old entry which is being removed.</returns>
        /// <exception cref="ArgumentNullException"> thrown if the supplied Key is null. </exception>
        public V Remove(K key)
        {
            if (key == null)
                throw new ArgumentNullException("Key cannot be null.");

            int index = GetMatchingOrNextAvailableBucket(key);

            if (IsIndexValid(index))
                return default(V);

            V oldValue = Table[index].Value;
            Table[index] = new Entry<K, V>(key, default(V));
            Size--;
            Placeholders++;

            return oldValue;
        }

        /// <summary>
        /// Resizes the HashMap.
        /// </summary>
        /// <returns> new applicable size of the map. </returns>
        private int ReSize()
        {
            int newSize = Table.Length * 2 + 1;

            while (!IsPrime(newSize))
                newSize++;

            return newSize;
        }

        /// <summary>
        /// checks if the number is Prime.
        /// </summary>
        /// <param name="num"> supplied possible size of the hash map. </param>
        /// <returns> true if the number is Prime, false if not. </returns>
        private bool IsPrime(int num)
        {
            if (num <= 1 || num % 2 == 0)
                return false;

            if (num == 2 || num == 3)
                return true;

            for (int i = 3; i * i <= num; i += 2)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Created new array with the updated map size and moves the entries accordingly.
        /// </summary>
        public void ReHash()
        {
            Entry<K, V>[] oldTable = Table;
            int newSize = ReSize();
            Table = new Entry<K, V>[newSize];
            threshold = (int)(newSize * loadFactor);
            Size = 0;
            Placeholders = 0;

            foreach (Entry<K, V> entry in oldTable)
            {
                if (IsEntryValid(entry))
                    Put(entry.Key, entry.Value);
            }
        }

        /// <summary>
        /// Returns an IEnumerator of all values in the HashMap
        /// </summary>
        /// <returns> an IEnumerable compatible object containing only the values of each Entry in the Table. </returns>
        public IEnumerable<V> Values()
        {
            List<V> values = new List<V>();

            foreach (Entry<K,V> entry in Table)
            {
                if (IsEntryValid(entry))
                    values.Add(entry.Value);
            }

            return values;
        }

        /// <summary>
        /// Returns an IEnumerator of all keys in the HashMap
        /// </summary>
        /// <returns> an IEnumerable compatible object containing only the keys of each Entry in the Table. </returns>
        public IEnumerable<K> Keys()
        {
            List<K> keys = new List<K>();

            foreach (Entry<K, V> entry in Table)
            {
                if (IsEntryValid(entry))
                    keys.Add(entry.Key);
            }

            return keys;
        }

        // Determines whether an entry is valid
        private bool IsEntryValid(Entry<K, V> entry)
        {
            return entry != null && entry.Value != null;
        }

        // Determines if an Index is valid
        private bool IsIndexValid(int index)
        {
            return index == -1 || Table[index] == null || Table[index].Value == null;
        }
    }
}



