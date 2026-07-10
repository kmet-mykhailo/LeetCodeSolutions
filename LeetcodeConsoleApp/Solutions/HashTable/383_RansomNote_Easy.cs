namespace LeetcodeConsoleApp.Solutions.HashTable;

public class RansomNote :ISolution {
    public void Run()
    {
        (string ransomNote, string magazine)[] inputs =
        [
            ("aa", "aab")
        ];
        foreach ((string ransomNote, string magazine)  in inputs)
        {
            var result = CanConstruct(ransomNote, magazine);
            Console.WriteLine(result);
        }
    }
    
    public bool CanConstruct(string ransomNote, string magazine)
    {
        var dict = new Dictionary<char, int>();
        foreach (var c in magazine)
        {
            if (dict.ContainsKey(c))
            {
                dict[c]++;
            }
            else
            {
                dict[c] = 1;
            }
        }

        foreach (var c in ransomNote)
        {
            if (!dict.ContainsKey(c) || dict[c] == 0)
            {
                return false;
            }
            dict[c]--;
        }
        
        return true;
    }
}