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
    /// StringKey class.
    /// </summary>
    public class StringKey : IComparable<StringKey>
    {
        public string KeyName { get; }

        /// <summary>
        /// Constructor - initializes property KeyName.
        /// </summary>
        /// <param name="keyName"> name to be used for hashing. </param>
        public StringKey(string keyName)
        {
            KeyName = keyName;
        }

        /// <summary>
        /// overridden Equals() method where StringKeys with same keynames will return as equals.
        /// </summary>
        /// <param name="obj"> Instance of the StringKey class. </param>
        /// <returns> True if both are equal, False if not. </returns>
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
                return false;

            StringKey other = obj as StringKey;
            return other != null && KeyName == other.KeyName;
        }

        /// <summary>
        /// Compares Items using their properties.
        /// </summary>
        /// <param name="other"> other stringKey. </param>
        /// <returns></returns>
        public int CompareTo(StringKey other)
        {
            return this.KeyName.CompareTo(other.KeyName);
        }

        /// <summary>
        /// Prints out the keyname and its hash code fro debugging purposes.
        /// </summary>
        /// <returns> the adjusted string. </returns>
        public override string ToString() => $"KeyName: {KeyName} HashCode: {GetHashCode()}";

        /// <summary>
        /// Generates a polynomial hash code for the KeyName using coefficient 31.
        /// </summary>
        /// <returns> An integer hash code representing the KeyName. </returns>
        public override int GetHashCode()
        {
            int hash = 0;
            int baseNum = 31;
           
            for (int i = 0; i < KeyName.Length; i++)
            {
                int power = Power(baseNum, i);
                hash += KeyName[i] * power;
            }

            return Math.Abs(hash);
            
        }

        /// <summary>
        /// Computes the result of raising a base number to an exponent.
        /// </summary>
        /// <param name="baseNum"> The base number. </param>
        /// <param name="exponent"> The exponent to raise the base to. </param>
        /// <returns> An integer result of baseNum raised to the power of exponent. </returns>
        private int Power(int baseNum, int exponent)
        {
            int result = 1;

            for (int i = 0; i < exponent; i++)
            {
                try
                {
                    result *= baseNum;
                }
                catch (OverflowException)
                {
                    result = result * baseNum;
                }
            }

            return result;
        }
    }
}
