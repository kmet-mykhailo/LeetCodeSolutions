namespace LeetcodeConsoleApp.Solutions.Greedy;

public class JumpGameII : ISolution {

    public void Run()
    {
        int[][] inputs =
        [
            [2, 3, 1, 1, 4], // 2
            [1,2,3], // 2
        ];
        foreach (var input in inputs)
        {
            var result = Jump(input);
            Console.WriteLine(result);
        }
    }
    
    public int Jump1(int[] nums)
    {
        // 2, 3, 1, 1, 4
        if(nums.Length == 1) return 0;
        var jumpCount = 1;
        var from = 1;
        var to = nums[0];
        while (to < nums.Length - 1)
        {
            var nextMaxJump = 1;
            for (var start = from ; start <= to; start++)
            {
                nextMaxJump = Math.Max(nextMaxJump, nums[start] + start);
            }

            from = to;
            to = nextMaxJump;
            jumpCount++;
        }
        return jumpCount;
    }
    
    public int Jump(int[] nums)
    {
        // 2, 3, 1, 1, 4
        int jumpCount = 0, currentMaxJump = 0, nextMaxJump = 0;
        for (var i = 0; i < nums.Length - 1; i++)
        {
            nextMaxJump = Math.Max(nextMaxJump, nums[i] + i);
            
            if (i == currentMaxJump)
            {
                currentMaxJump = nextMaxJump;
                jumpCount++;
            }
        }
        return jumpCount;
    }
}