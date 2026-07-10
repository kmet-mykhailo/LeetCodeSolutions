namespace LeetcodeConsoleApp.Solutions.TwoPointers;

public class ReverseWordsInString : ISolution {
    public void Run()
    {
        string[] inputs =
        [
            "the sky is blue"
        ];
        foreach (var input in inputs)
        {
            var result = ReverseWords(input);
            Console.WriteLine($"Result:{result}");
        }
    }
    
    
    public string ReverseWords(string s)
    {
        var list = new List<string>();
        var startIndex = -1;
        for (int i = s.Length -1 ; i >=0; i--)
        {
            if (s[i] == ' ')
            {
                if (startIndex != -1)
                {
                    list.Add($"'{s.Substring(i+1, startIndex - i)}'");
                    startIndex = -1;
                }
            }
            else
            {
                if (startIndex == -1)
                {
                    startIndex = i;
                }
            }
        }
        
        if (startIndex != -1)
        {
            list.Add($"'{s.Substring(0, startIndex+1)}'");
        }
       return string.Join(" ", list);
    }
    
}