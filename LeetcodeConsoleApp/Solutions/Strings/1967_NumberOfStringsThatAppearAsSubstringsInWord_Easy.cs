namespace LeetcodeConsoleApp.Solutions.Strings;

public class NumberOfStringsThatAppearAsSubstringsInWord : ISolution{
    public void Run()
    {
        (string[] patterns, string word)[] inpus = [];
        foreach ((string[] patterns, string word) in inpus)
        {
            var resutl = NumOfStrings(patterns, word);
            Console.WriteLine(resutl);
        }
    }
    
    public int NumOfStrings(string[] patterns, string word)
    {
        var result = 0;
        foreach (var pattern in patterns)
        {
            if (word.Contains(pattern))
            {
                result++;
            }
        }
        
        return result;
    }
}