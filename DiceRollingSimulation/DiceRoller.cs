using System;

namespace DiceRollingSimulation
{
    public class DiceRoller
    {
        public int[] RollDice(int numberOfRolls)
        {
            // Array index 0 represents sum of 2, index 10 represents sum of 12
            int[] results = new int[11];
            Random random = new Random();

            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = random.Next(1, 7);
                int die2 = random.Next(1, 7);
                int sum = die1 + die2;

                results[sum - 2]++;
            }

            return results;
        }
    }
}