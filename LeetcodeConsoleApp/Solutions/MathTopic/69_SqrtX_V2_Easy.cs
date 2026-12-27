namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class SqrtXVersion2 : ISolution<int, int>, ISolution
{
    public int Solve(int x)
    {
        var good = 0L;
        var bad = x + 1L;
        Console.WriteLine(bad);
        while (bad - good > 1)
        {
            var mid = good + (bad - good) / 2;

            if (mid * mid > x)
            {
                bad = mid;
            }
            else
            {
                good = mid;
            }
        }

        return (int)good;
    }

    public void Run()
    {
        int[] inputs = [2147483647];
        foreach (var input in inputs)
        {
            var result = Solve(input);
            Console.WriteLine(result);
        }
    }
}