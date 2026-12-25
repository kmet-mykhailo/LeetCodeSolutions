namespace LeetcodeConsoleApp.Solutions.TwoPointers;

public class LongestPalindromicSubstring : ISolution {
    public void Run()
    {
        string[] inputs = ["babad"];
        foreach (var input in inputs)
        {
            var result = LongestPalindrome(input);
            Console.WriteLine(result);
        }
    }
    
    // babad 
    // babed
    // babab
    // abcac
    public string LongestPalindrome(string s)
    {
        var result = string.Empty;
        for (var i = 0; i < s.Length; i++)
        {
            var left = i;
            var right = i;
            while (left >= 0 && right < s.Length && s[left] == s[right])
            {
                if (right - left + 1 > result.Length)
                {
                    result = s.Substring(left, right - left + 1);
                }

                left--;
                right++;
            }
            
            left = i;
            right = i+1;
            while (left >= 0 && right < s.Length && s[left] == s[right])
            {
                if (right - left + 1 > result.Length)
                {
                    result = s.Substring(left, right - left + 1);
                }

                left--;
                right++;
            }
        }

        return result;
    }
}