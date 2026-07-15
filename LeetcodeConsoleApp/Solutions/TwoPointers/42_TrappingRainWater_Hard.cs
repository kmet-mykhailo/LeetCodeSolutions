namespace LeetcodeConsoleApp.Solutions.TwoPointers;

public class TrappingRainWater : ISolution {
    public void Run()
    {
        int[][] inputs = [
            [0,1,0,2,1,0,1,3,2,1,2,1], // 6
        ];
        foreach (var input in inputs)
        {
            var result = Trap(input);
            Console.WriteLine($"Result: {result}");
        }
    }
    
    public int Trap(int[] height)
    {
        var maxValuesFromLeft = new int[height.Length];
        var maxValuesFromRight = new int[height.Length];
        var leftMax = 0;
        var rightMax = 0;
        for (int i = 0, j = height.Length - 1; i < height.Length; i++, j--)
        {
            maxValuesFromLeft[i] = leftMax;
            leftMax = height[i]> leftMax ? height[i] : leftMax;
            maxValuesFromRight[j] = rightMax;
            rightMax = height[j]> rightMax ? height[j] : rightMax;
        }
        
        var totalVolume = 0;
        for (int i = 0; i < height.Length; i++)
        {
            var potentialVolume = maxValuesFromLeft[i] < maxValuesFromRight[i] ? maxValuesFromLeft[i] : maxValuesFromRight[i];
            var volume = potentialVolume - height[i];
            if (volume > 0)
            {
                totalVolume += volume;
            }
        }
        
        return totalVolume;
    }
}
