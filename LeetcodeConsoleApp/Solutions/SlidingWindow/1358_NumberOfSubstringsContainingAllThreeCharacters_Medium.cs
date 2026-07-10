namespace LeetcodeConsoleApp.Solutions.SlidingWindow;

public class NumberOfSubstringsContainingAllThreeCharacters : ISolution {
    public void Run()
    {
        string[] inputs = [
            "abcabc", // 10
            "aaacb", // 3
        ];
        foreach (var input in inputs)
        {
            var result = NumberOfSubstrings(input);
            Console.WriteLine(result);
        }
    }
    
    public int NumberOfSubstrings(string s)
    {
        int count = 0;
        var arr = new [] {0,0,0};
        
        
        for (int left = 0, right = 0; right < s.Length; right++)
        {
            arr[s[right] - 'a']++;
            
            while(arr[0]>0 && arr[1]>0 && arr[2]>0)
            {
                count += s.Length - right;
                arr[s[left] - 'a']--;
                left++;
            }
        }

        return count;
    }

}