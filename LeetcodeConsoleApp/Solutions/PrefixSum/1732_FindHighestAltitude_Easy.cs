namespace LeetcodeConsoleApp.Solutions.PrefixSum;

public class FindHighestAltitude : ISolution
{

    public void Run()
    {
        int[][] inputs =
        [
            [-5,1,5,0,-7], // 1
            [-4,-3,-2,-1,4,3,2], // 0
        ];

        foreach (var input in inputs)
        {
            var result = LargestAltitude(input);
            Console.WriteLine(result);
        }
    }
    
    public int LargestAltitude(int[] gain)
    {
        var max = 0;
        var current = 0;
        foreach (var currentGain in gain)
        {
            current += currentGain;
            if(current>max) max = current;
        }
        
        return max;
    }
}