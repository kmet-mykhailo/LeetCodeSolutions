namespace LeetcodeConsoleApp.Solutions.Strings;

public class LengthOfLastWordSolution : ISolution {
    public void Run()
    {
       string[] inputs = [
           "   fly me   to   the moon  ",// 4
           "a"
       ];

       foreach (var s in inputs)
       {
           var result = LengthOfLastWord(s);
           Console.WriteLine(result);
       }
    }
    
    public int LengthOfLastWord(string s) 
    {
        int start = 0;
        for (int i = s.Length-1; i >= 0; i--)
        {
            if (start > 0 && s[i] == ' ')
            {
                return start - i - 1;
            }

            if (start == 0 && s[i] != ' ')
            {
                start = i + 1;
            }
        }
        
        return start;
    }
}