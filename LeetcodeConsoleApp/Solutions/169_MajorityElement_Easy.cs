namespace LeetcodeConsoleApp.Solutions;

public class MajorityElementSolution : ISolution {
    public void Run()
    {
        int[][] inputs = [ 
            [3,2,3], // 3
            [2,2,1,1,1,2,2] // 2
        ];

        foreach (var input in inputs)
        {
            var result = MajorityElement(input);
            Console.WriteLine($"Result: {result}");
        }
    }

    public int MajorityElement(int[] nums)
    {
        int votes = 0;
        int candidate = -1;
        foreach (var num in nums)
        {
            if (votes == 0)
            {
                candidate = num;
            }
            
            votes += candidate == num ? 1 : -1;
        }
        return candidate;
    }
    
    public int MajorityElement1(int[] nums)
    {
        var uniqueNums = new Dictionary<int, int>();
        var half =  nums.Length / 2 + 1;
        foreach (var t in nums)
        {
            if (!uniqueNums.TryAdd(t, 1))
            {
                uniqueNums[t]++;
            }
            
            if(uniqueNums[t] == half)
                return t;
        }
        return -1;
    }
    
}