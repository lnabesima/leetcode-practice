using Leetcode.Solutions;

namespace Leetcode.Tests;

public class ProgramTests
{
    private static IList<IList<string>> Normalize(IList<IList<string>> groups) =>
        [.. groups
        .Select(group => (IList<string>)[.. group.Order(StringComparer.Ordinal)])
        .OrderBy(group => string.Join(",", group), StringComparer.Ordinal)];

    public class FunctionalCorrectness
    {
        public static TheoryData<string, string[], IList<IList<string>>> GroupAnagramsFunctionalCorrectnessTests()
        {
            return new TheoryData<string, string[], IList<IList<string>>>
            {
                { "correct anagrams", ["act", "pots", "tops", "cat", "stop", "hat"], [["hat"], ["act", "cat"], ["stop", "pots", "tops"]] },
                { "the correct anagrams even with repeated items", ["eat", "eat", "tea"], [["eat", "eat", "tea"]] },
                { "one empty anagram group", [""], [[""]] },
                { "one group with multiple empty spaces", ["", ""], [["", ""]] },
                { "one group with a single letter", ["a"], [["a"]] },
                { "n groups with one element each", ["bat", "coke", "petal", "status"], [["bat"], ["coke"], ["petal"], ["status"]] },
                { "the correct anagrams with elements with the same letters but different frequencies", ["ab", "aabb", "aaab", "abbb", "aabbb"], [["ab"], ["aabb"], ["aaab"], ["abbb"], ["aabbb"]] },
                { "the correct anagrams with elements with more than 10 repeated letters", ["aaaaaaaaaaab", "abbbbbbbbbbb"], [["aaaaaaaaaaab"], ["abbbbbbbbbbb"]] },
            };
        }

        [Theory]
        [MemberData(nameof(GroupAnagramsFunctionalCorrectnessTests))]
        public void Solves_For_Valid_Inputs(string _, string[] initialArray, IList<IList<string>> expectedResult)
        {
            IList<IList<string>> actualResult = Program.GroupAnagrams(initialArray);
            Assert.Equal(Normalize(expectedResult), Normalize(actualResult));
        }
    }


    public class Performance
    {
        [Fact]
        public void GroupAnagrams_PerformsEfficiently_WithLargeDataset()
        {
            // Arrange
            int size = 10_000;
            string ab1 = new string('a', 50) + new string('b', 50);
            string ab2 = new string('b', 50) + new string('a', 50);
            string cd1 = new string('c', 50) + new string('d', 50);
            string cd2 = new string('d', 50) + new string('c', 50);

            string[] strs = [.. Enumerable.Range(0, size).Select(i => {
               if(i % 2 == 0) return i %4 == 0 ? ab1 : ab2;
               return i % 4 == 1 ? cd1 : cd2;
           })];

            // Act
            IList<IList<string>> actualResult = Program.GroupAnagrams(strs);


            // Assert
            Assert.Equal(2, actualResult.Count);
            Assert.All(actualResult, group => Assert.Equal(size / 2, group.Count));
        }
    }
}
