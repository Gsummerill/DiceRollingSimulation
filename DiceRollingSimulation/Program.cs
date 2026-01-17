using System;

namespace DiceRollingSimulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");

            int totalRolls = int.Parse(Console.ReadLine());

            DiceRoller diceRoller = new DiceRoller();
            int[] rollResults = diceRoller.RollDice(totalRolls);

            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {totalRolls}.\n");

            for (int i = 0; i < rollResults.Length; i++)
            {
                int diceTotal = i + 2;
                int percentage = (int)Math.Round((double)rollResults[i] / totalRolls * 100);

                Console.Write($"{diceTotal}: ");

                for (int j = 0; j < percentage; j++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }
}