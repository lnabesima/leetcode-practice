using System.Diagnostics.CodeAnalysis;

namespace Leetcode.Solutions;

public class Program
{
    public static IList<IList<string>> GroupAnagrams(string[] strs)
    {
        // time complexity: O(m * n)
        // space complexity: O(m * n)
        Dictionary<string, IList<string>> solution = [];
        const int LETTER_CODE_A = 97;

        foreach (string str in strs)
        {
            int[] letterCounter = new int[26];
            foreach(char letter in str)
            {
                var letterCode = letter - LETTER_CODE_A;
                letterCounter[letterCode]++;
            };
            string letterCounterString = string.Join(",", letterCounter);

            bool stringExistsInDictionary = solution.TryGetValue(letterCounterString, out IList<string>? currentValue);
            if (!stringExistsInDictionary)
            {
                solution.TryAdd(letterCounterString, [str]);
                continue;
            }
            currentValue?.Add(str);
        };

        return [.. solution.Values];
    }

    [ExcludeFromCodeCoverage]
    static void Main() {
        GroupAnagrams(["act", "pots", "tops", "cat", "stop", "hat"]);
    }
}
