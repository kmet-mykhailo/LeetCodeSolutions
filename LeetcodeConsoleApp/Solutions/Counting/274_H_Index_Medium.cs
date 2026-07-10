namespace LeetcodeConsoleApp.Solutions.Counting;

public class HIndexSolution : ISolution {
    public void Run()
    {
        int[][] inputs = [
            [0],
            [1,3,1],
            [3,0,6,1,5],
            [100],
            [5, 5, 5, 5, 5]
        ];
        foreach (var input in inputs)
        {
            var result = HIndex(input);
            Console.WriteLine(result);
        }
    }
    
    // 0, 1, 3, 5, 6
    // 0, 1, 2, 4, 5
    
    // 5, 5, 5, 5, 5
    // 0, 1, 2, 4, 5
    
    // 5, 5, 5, 5, 5
    // 0, 1, 2, 4, 5
    public int HIndex1(int[] citations)
    {
        Array.Sort(citations);
        var i = 1;
        while (true)
        {
            if (i > citations.Length || i > citations[^i])
            {
                return i - 1;
            }

            i++;
        }
    }
    
    public int HIndex(int[] citations)
    {
        var counts = new int[citations.Length + 1];
        foreach (var item in citations)
        {
            if (item >= citations.Length)
            {
                counts[citations.Length]++;
            }
            else
            {
                counts[item]++;
            }
        }
        
        var paperCount = 0;

        for (var i = citations.Length; i >= 0; i--)
        {
            paperCount += counts[i];
            if (i <= paperCount)
            {
                return i;
            }
        }
        
        return 0;
    }
}