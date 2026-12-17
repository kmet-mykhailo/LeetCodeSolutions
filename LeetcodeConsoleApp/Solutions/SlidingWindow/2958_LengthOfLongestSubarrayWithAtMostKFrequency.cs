namespace LeetcodeConsoleApp.Solutions.SlidingWindow;

public class LengthOfLongestSubarrayWithAtMostKFrequency : ISolution
{
    public void Run()
    {
        (int[] nums, int k)[] inputs = [
            ([1, 2, 3, 1, 2, 3, 1, 2], 2),
            ([1], 1)
        ];
        foreach (var (nums, k)  in inputs)
        {
            var result = MaxSubarrayLength(nums, k);
            Console.WriteLine(result);
        }
    }
    
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var usedNumberCounts = new Dictionary<int, int>();

        var left = 0;
        var longestSubarrayLength = 0;

        for (var right = 0; right < nums.Length; right++)
        {
            Add(usedNumberCounts, nums[right]);
            
            // while not good reduce move left index
            while(!IsGood(usedNumberCounts, nums[right], k))
            {
                usedNumberCounts[nums[left]]--;
                left++;
            }
            
            // check if best
            longestSubarrayLength = Math.Max(longestSubarrayLength, right - left + 1);
        }
        
        return longestSubarrayLength;
    }

    private static void Add(Dictionary<int, int> usedNumberCounts, int number)
    {
        if (usedNumberCounts.TryGetValue(number, out var value))
        {
            usedNumberCounts[number] = ++value;
        }
        else
        {
            usedNumberCounts.Add(number, 1);
        }
    }

    private static bool IsGood(Dictionary<int, int> usedNumberCounts, int number, int k) =>
        usedNumberCounts[number] <= k;    
}