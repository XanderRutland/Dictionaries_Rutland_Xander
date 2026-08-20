using System.Collections;
using System.Collections.Generic;

namespace Dictionaries_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is the dictionary, this holds values.
           Dictionary<int, string> topGames = new Dictionary<int, string>();
            topGames.Add(1, "The Legend of Zelda: Breath of the Wild");
            topGames.Add(2, "Minecraft");
            topGames.Add(3, "Portal 2");
            topGames.Add(4, "Dark Souls");
            topGames.Add(5, "The Witcher 3");
            topGames.Add(6, "Super Mario Odyssey");
            topGames.Add(7, "Celeste");
            topGames.Add(8, "Hollow Knight");
            topGames.Add(9, "Red Dead Redemption 2");
            topGames.Add(10, "God of War");

            // This prints the games to the console.
            foreach (KeyValuePair<int, string> kvp in topGames)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");

            }

            if (topGames.ContainsKey(1))
            {
                Console.WriteLine($"My favorite game is: {topGames[1]}!");

            }

            // This runs code if someone tries to get the eleventh game.
            string result = "";

            topGames.TryGetValue(11, out result);

            if (result != "")
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("There is no game in the eleventh position.");
            }

            // This changes Sonic Adventures 2 to Rocket League, then writes the value to the console.
            if (topGames.ContainsKey(5))
            {
                topGames[5] = "Stardew Valley";
            }


            Console.WriteLine(topGames[5]);



            // Hashtable is set up with values
            Hashtable hashTable = new Hashtable(topGames);

            string favGame = (string)hashTable[1];
            Console.WriteLine($"Favorite Game: {favGame}");

            Hashtable capitals = new Hashtable()
            {
                { "Oklahoma", "Oklahoma City" },
                { "Texas", "Austin" },
                { "California", "Sacramento" },
                { "New York", "Albany" },
                { "Florida", "Tallahassee" },

            };

            // Writes values to the console.
            foreach (DictionaryEntry kvp in capitals)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");

            }

            // This clears everything in the Hashtable.
            capitals.Clear();

        }
    }
}
