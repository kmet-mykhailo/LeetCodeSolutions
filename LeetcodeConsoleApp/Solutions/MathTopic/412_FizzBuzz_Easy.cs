namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class FizzBuzzSolution : ISolution {
    public void Run()
    {
        int[] inputs = [100];
        foreach (var input in inputs)
        {
            IList<string> result = FizzBuzz(input);
            Console.WriteLine(string.Join(", ", result));
        }
    }
    
    public IList<string> FizzBuzz(int n)
    {
        var result = new List<string>();
        (int, string)[] ruleset = 
        [
            (15, "FizzBuzz"),
            (3, "Fizz"),
            (5, "Buzz")
        ];
        for (int i = 1; i <=n; i++)
        {
            string? current =  null;
            foreach ((int key, string value) in ruleset)
            {
                if (i % key != 0) continue;
                current = value;
                break;
            }
            result.Add(current?? i.ToString());
        }
        
        return result;
    }
}