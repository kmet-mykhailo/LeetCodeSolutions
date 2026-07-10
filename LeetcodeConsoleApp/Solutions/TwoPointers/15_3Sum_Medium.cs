namespace LeetcodeConsoleApp.Solutions.TwoPointers;

public class ThreeSumSolution : ISolution {
    public void Run()
    {
        int[][] inputs =[
            //[-1, 0, 1, 2, -1, -4],
            [1,2,0,1,0,0,0,0]
        ];
        foreach (var input in inputs)
        {
            var result = ThreeSum(input);
            foreach (var item in result)
            {
                Console.WriteLine(string.Join(",", item));
            }
        }
    }
    
    public IList<IList<int>> ThreeSum(int[] nums)
    {
        Array.Sort(nums);
        var result = new List<IList<int>>();
        for (int i = 0; i < nums.Length; i++)
        {
            // if value is the same then skip it to remove duplicates
            if (i > 0 && nums[i] == nums[i - 1])
            {
                continue;
            }
            
            // if value is more than 0 then it is not possible to sum up 0
            if (nums[i] > 0)
            {
                break;
            }
            
            var target = 0 - nums[i];
            for (int j = i + 1, k = nums.Length - 1; j < k;)
            {
                if (nums[i] + nums[j] + nums[k] == 0)
                {
                    result.Add([nums[i], nums[j], nums[k]]);
                    j++;
                    k--;
                    while (j < k && nums[j-1] == nums[j])
                    {
                        j++;
                    }
                }
                else if (nums[j] + nums[k] > target)
                {
                    k--;
                }
                else
                {
                    j++;
                }
            }
        }
        return result;
    }
}