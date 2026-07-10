namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class ReverseInteger : ISolution {
    public void Run()
    {
        int[] inputs = [
            -321,
            // 1, 
            //-2147483412
        ];
        foreach (var input in inputs)
        {
            var result = Reverse(input);
            Console.WriteLine(result);
        }
    }
    
    public int Reverse(int x)
    {
        long value = x;
        long result = 0;
        while (value!=0)
        {
            result = result*10 + value % 10;
            value /= 10;
        }
        
        return result is > int.MaxValue or < int.MinValue ? 0 : (int)result;
    }
}