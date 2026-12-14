import { groupAnagrams } from "../src/solution";

describe("groupAnagrams", () => {
  const normalize = (groups: string[][]): string[][] => groups.map((group) => group.toSorted()).toSorted();

  describe("Function correctness", () => {
    test.each<[string, string[], string[][]]>([
      [
        "the correct anagrams",
        ["act", "pots", "tops", "cat", "stop", "hat"],
        [["hat"], ["act", "cat"], ["stop", "pots", "tops"]],
      ],
      [
        "the correct anagrams even with repeated items",
        ["eat", "eat", "tea"],
        [["eat", "eat", "tea"]],
      ],
      ["one empty anagram group", [""], [[""]]],
      [
        "one group with multiple empty spaces",
        ["", ""],
        [["", ""]],
      ],
      ["one group with a single letter", ["a"], [["a"]]],
      [
        "n groups with one element each",
        ["bat", "coke", "petal", "status"],
        [["bat"], ["coke"], ["petal"], ["status"]],
      ],
      [
        "the correct anagrams with elements with the same letters but different frequencies",
        ["ab", "aabb", "aaab", "abbb", "aabbb"],
        [["ab"], ["aabb"], ["aaab"], ["abbb"], ["aabbb"]],
      ],
      [
        "the correct anagrams with elements with more than 10 repeated letters",
        ["aaaaaaaaaaab", "abbbbbbbbbbb"],
        [["aaaaaaaaaaab"], ["abbbbbbbbbbb"]],
      ],
    ])("should find %s", (_, strs, expected) => {
      expect(normalize(groupAnagrams(strs))).toEqual(normalize(expected));
    });
    it("should perform efficiently with a large dataset", () => {
            const size = 10_000;
            const ab1 = "a".repeat(50) + "b".repeat(50);
            const ab2 = "b".repeat(50) + "a".repeat(50);
            const cd1 = "c".repeat(50) + "d".repeat(50);
            const cd2 = "d".repeat(50) + "c".repeat(50);
    
            const strs = Array.from({ length: size }, (_, i) => {
              if (i % 2 === 0) return i % 4 === 0 ? ab1 : ab2;
              return i % 4 === 1 ? cd1 : cd2;
            });
    
            const result = groupAnagrams(strs);
    
            expect(result).toHaveLength(2);
            expect(result[0]).toHaveLength(size / 2);
            expect(result[1]).toHaveLength(size / 2);
          });
  });

});
