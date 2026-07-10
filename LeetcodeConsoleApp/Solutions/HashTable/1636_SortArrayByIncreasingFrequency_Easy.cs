namespace LeetcodeConsoleApp.Solutions.HashTable;

public class SortArrayByIncreasingFrequency : ISolution {
    public void Run()
    {
        int[][] inputs =
        [
            //[1,1,2,2,2,3],
            [2,3,1,3,2]
        ];
        foreach (var input in inputs)
        {
            var result = FrequencySort(input);
            Console.WriteLine($"{string.Join(", ", result)}");
        }
    }
    
    public int[] FrequencySort(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        foreach (var num in nums)
        {
            if (!dict.TryAdd(num, 1))
            {
                dict[num]++;
            }
        }
        
        Array.Sort(nums, (a, b) => dict[a] == dict[b] ? b-a : dict[a] - dict[b]);

        return nums;
    }
}