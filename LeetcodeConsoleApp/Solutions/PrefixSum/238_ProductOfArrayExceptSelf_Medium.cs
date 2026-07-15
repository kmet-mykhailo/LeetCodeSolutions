namespace LeetcodeConsoleApp.Solutions.PrefixSum;

public class ProductOfArrayExceptSelf : ISolution {
    public void Run()
    {
        int[][] inputs = [
            //[1,2,3,4],
            [2, 4, 3, 5]
        ];
        foreach (var input in inputs)
        {
            var result = ProductExceptSelf(input);
            Console.WriteLine($"Result: [{string.Join(",", result)}]");
        }
    }
    
    public int[] ProductExceptSelf(int[] nums)
    {
        var forward = new int[nums.Length];
        var back = new int[nums.Length];
        forward[0] = 1;
        back[^1] = 1;
        for (var i = 1; i < nums.Length ; i++)
        {
            forward[i] = nums[i-1] * forward[i-1];
            back[back.Length - i - 1] = nums[^i] * back[^i];
        }
        
        var result = new int[nums.Length];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = forward[i] * back[i];
        }

        return result;
    }
}