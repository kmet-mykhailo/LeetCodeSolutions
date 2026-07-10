namespace LeetcodeConsoleApp.Solutions.HashTable;

public class NumberOfGoodPairs : ISolution {
    public void Run()
    {
        int[][] inputs = [[1,2,3,1,1,3]];
        foreach (var input in inputs)
        {
            var result = NumIdenticalPairs(input);
            Console.WriteLine(result);
        }
    }
    
    public int NumIdenticalPairs1(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var count =0;
        for (var i = 0; i < nums.Length; i++)
        {
            if (dict.ContainsKey(nums[i]))
            {
                dict[nums[i]]++;
            }
            else
            {
                dict.Add(nums[i], 1);
            }
        }

        
        foreach (var pair in dict)
        {
            count += (pair.Value * pair.Value - pair.Value)/2;
        }
        
        return count;
    }
    
    public int NumIdenticalPairs(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        var count = 0;
        foreach (var num in nums)
        {
            if (dict.ContainsKey(num))
            {
                count+=dict[num];
                dict[num]++;
            }
            else
            {
                dict.Add(num, 1);
            }
        }
        
        
        return count;
    }
}