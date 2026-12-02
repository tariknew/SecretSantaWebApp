using System.Collections.Generic;
using System.Security.Cryptography;

namespace Helpers.Utilities
{
    public static class RandomizationHelper
    {
        public static void Shuffle<T>(this IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);

                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }
}
