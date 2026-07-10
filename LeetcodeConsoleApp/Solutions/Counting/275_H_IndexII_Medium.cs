namespace LeetcodeConsoleApp.Solutions.Counting;

public class HIndex2: ISolution {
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
    public int HIndex(int[] citations)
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

}