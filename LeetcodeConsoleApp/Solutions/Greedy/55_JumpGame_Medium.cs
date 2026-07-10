namespace LeetcodeConsoleApp.Solutions.Greedy;

public class JumpGam : ISolution {
    public void Run()
    {
        int[][] inputs = [
            [2,3,1,1,4],
            [3,2,1,0,4],
            [1,0,1,0]
        ];
        foreach (var input in inputs)
        {
            var result = CanJump(input);
            Console.WriteLine(result);
        }
    }
    
    public bool CanJump(int[] nums)
    {
        var destination = nums.Length - 1;
        for (int i = destination - 1; i >= 0 ; i--)
        {
            if (nums[i] >= destination - i)
            {
                destination = i;
            }
        }
        
        return destination == 0;
    }

}