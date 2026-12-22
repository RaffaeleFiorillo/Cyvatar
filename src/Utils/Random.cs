using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyvatar.src.Utils
{
    public static class Random
    {
        /// <summary>
        /// </summary>
        /// <returns>A random double number between 0.0 and 1.0.</returns>
        public static double RandDouble()
        {
            return System.Random.Shared.NextDouble();
        }

        /// <summary>
        /// </summary>
        /// <param name="minValue">Lower Limit</param>
        /// <param name="maxValue">Upper Limit</param>
        /// <returns>A random integer within a specific range.</returns>
        public static int RandRange(int minValue, int maxValue)
        {
            return System.Random.Shared.Next(minValue, maxValue);
        }

        /// <summary>
        /// </summary>
        /// <param name="maxValue">Upper Limit.</param>
        /// <returns>A random non-negative integer that is less than maxValue.</returns>
        public static int RandInt(int maxValue)
        {
            return System.Random.Shared.Next(maxValue);
        }

        /// <summary>
        /// </summary>
        /// <typeparam name="T">The type of the items to choose from.</typeparam>
        /// <param name="items">The list where the item will be chosen at random.</param>
        /// <returns>A random item from a list</returns>
        public static T ChooseRandom<T>(List<T> items)
        {
            return items[RandInt(items.Count)];
        }

        public static T ChooseRandom<T>(IEnumerable<T> items, int count=0)
        {
            T selected = default!;

            if (count == 0)
            {
                foreach (T item in items)
                {
                    count++;

                    if (RandInt(count) == 0)
                        selected = item;
                }
            }

            return selected;
        }

        /// <summary>
        /// Choose an item from a list using weighting probability.
        /// </summary>
        /// <typeparam name="T">The type of item that will be chosen</typeparam>
        /// <param name="items"></param>
        /// <returns>Randomly chosen item based on weighted probability.</returns>
        public static T ChooseWeighted<T>(List<(T item, float weight)> items)
        {
            float total = 0f;
            for (int i = 0; i < items.Count; i++)
                total += items[i].weight;

            float r = (float)System.Random.Shared.NextDouble() * total;

            for (int i = 0; i < items.Count; i++)
            {
                r -= items[i].weight;
                if (r <= 0f)
                    return items[i].item;
            }

            return items[^1].item;
        }
    }
}
