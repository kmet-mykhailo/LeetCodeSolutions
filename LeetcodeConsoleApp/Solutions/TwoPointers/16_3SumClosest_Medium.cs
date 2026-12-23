namespace LeetcodeConsoleApp.Solutions.TwoPointers;

public class ThreeSumClosestSolution: ISolution {
    public void Run()
    {
        (int[] nums, int target)[] inputs = 
        [
            //([-10, -8, -7, -2, 2, 5, 13], 1), // -10 -2 + 13 = 1
            ([7,8,9], -1),
        ];
        foreach ((var nums, var target) in inputs)
        {
            var result = ThreeSumClosest(nums, target);
            Console.WriteLine(result);
        }
    }
    
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);
        var best = 100_000;
        for(var i = 0; i < nums.Length; i++)
        {
            var fixedNumber = nums[i];
            if (i > 0 && fixedNumber == nums[i - 1]) // skip duplicates
                continue;
            var left = i + 1;
            var right = nums.Length - 1;
            while (left < right)
            {
                var sum =  fixedNumber + nums[left] + nums[right];
                if (Math.Abs(sum - target) < Math.Abs(best - target))
                {
                    best = sum;
                }

                if (sum > target)
                {
                    right--;
                }
                else
                {
                    left++;
                }
            }
        }

        return best;
    }
}