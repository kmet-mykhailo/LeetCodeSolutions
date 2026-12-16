namespace LeetcodeConsoleApp.Solutions.PrefixSum;

public class SumOfAllOddLengthSubarraysSolution : ISolution
{
    private static int SumOddLengthSubarrays(int[] arr)
    {

        var prefixSumArr = new int[arr.Length];

        var sum = 0;
        for (var i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
            prefixSumArr[i] = sum;
        }

        var sumArrayLength = 3;
        var totalSum = prefixSumArr[^1];
        while (sumArrayLength <= arr.Length)
        {
            totalSum += prefixSumArr[sumArrayLength - 1];
            for (var i = 0; i < arr.Length - sumArrayLength; i++)
            {
                var value = prefixSumArr[sumArrayLength + i] - prefixSumArr[i];
                totalSum += value;
            }
            sumArrayLength += 2;
        }

        return totalSum;
    }

    public void Run()
    {
        int[][] inputs = [[1, 4, 2, 5, 3]];
        foreach (var input in inputs)
        {
            var result = SumOddLengthSubarrays(input);
            Console.WriteLine($"Result: {result}");
        }
    }
}
