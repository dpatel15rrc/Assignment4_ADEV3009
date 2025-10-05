/*
 * Name: Dharmi Patel
 * Program: Business Information Technology
 * Course: ADEV-3009 Data Structures and Algorithms
 * Created: 2025-04-14
 * Updated: 
 */

namespace TestLibrary
{
    public class Adventure
    {
        public HashMap<StringKey, Item> BackPack;

        /// <summary>
        /// reads item data from the given file and populates the BackPack.
        /// </summary>
        /// <param name="filename"> Path to the item data text file. </param>
        /// <exception cref="ArgumentNullException"> thrown if filename is null. </exception>
        /// <exception cref="ArgumentException"> thrown if filename not found. </exception>
        public Adventure (string filename)
        {
            BackPack = new HashMap<StringKey, Item>();

            if (filename == null)
                throw new ArgumentNullException("filename is null.");

            if (!File.Exists(filename))
                throw new ArgumentException("file not found");

            string[] lines = File.ReadAllLines(filename);

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length != 3) continue;

                string name = parts[0].Trim();
                if (!int.TryParse(parts[1].Trim(), out int goldPieces)) continue;
                if (!double.TryParse(parts[2].Trim(), out double weight)) continue;

                Item item = new Item(name, goldPieces, weight);
                BackPack.Put(new StringKey(name), item);
            }
        }

        /// <summary>
        /// Prints all non-zero-value items in alphabetical order by item name.
        /// </summary>
        /// <returns> formatted string of all items in backpack. </returns>
        public string PrintLootMap()
        {
            List<Item> items = BackPack.Values().Where(item => item.GoldPieces > 0).OrderBy(item => item.Name).ToList();

            List<string> lines = new List<string>();
            foreach (Item item in items)
                lines.Add(item.ToString());

            return string.Join("\n", lines) + "\n";
        }
    }
}
