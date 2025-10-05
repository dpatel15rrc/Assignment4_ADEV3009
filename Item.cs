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
    /// Item class.
    /// </summary>
    public class Item : IComparable<Item>
    {
        public string Name { get; }
        public int GoldPieces { get; }
        public double Weight { get; }

        /// <summary>
        /// constructor - initializes properties for Name, GoldPieces, Weight
        /// </summary>
        /// <param name="name"> Name of an item. </param>
        /// <param name="goldPieces"> Worth of the item in GoldPieces. </param>
        /// <param name="weight"> Weight of the item in kg. </param>
        public Item (string name, int goldPieces, double weight)
        {
            Name = name;
            GoldPieces = goldPieces;
            Weight = weight;
        }

        /// <summary>
        /// overridden Equals() method where items with same properties will return as equals.
        /// </summary>
        /// <param name="obj"> Instance of the Item class. </param>
        /// <returns> True if both are equal, False if not. </returns>
        public override bool Equals (object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
                return false;

            Item other = obj as Item;
            return other != null &&
                   Name == other.Name &&
                   GoldPieces == other.GoldPieces &&
                   Weight == other.Weight;
        }

        /// <summary>
        /// Compares Items using their properties.
        /// </summary>
        /// <param name="other"> other item. </param>
        /// <returns> 0 if both Items are equal. 1 if original Item is smaller than other Item. 2 if original Item is larger than other Item. </returns>
        public int CompareTo(Item other)
        {
            return this.Name.CompareTo(other.Name);
        }

        /// <summary>
        /// Prints out the names, gold pieces and weight of each item.
        /// </summary>
        /// <returns> the adjusted string. </returns>
        public override string ToString() => $"{Name} is worth {GoldPieces}gp and weighs {Weight}kg";

    }
}
