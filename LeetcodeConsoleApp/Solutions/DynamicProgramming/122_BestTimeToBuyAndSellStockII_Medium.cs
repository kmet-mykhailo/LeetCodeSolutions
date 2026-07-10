namespace LeetcodeConsoleApp.Solutions.DynamicProgramming;

public class BestTimeToBuyAndSellStockII : ISolution {
    public void Run()
    {
        int[][] inputs = [
            [7,1,5,3,6,4], // 7
            [1,2,3,4,5], // 4
            [7,6,4,3,1], // 0
        ];
        foreach (var input in inputs)
        {
            var result = MaxProfit(input);
            Console.WriteLine(result);
        }
    }
    
    public int MaxProfit(int[] prices)
    {
        var profit = 0;
        for (var i = 1; i < prices.Length; i++)
        {
            if (prices[i] - prices[i-1] > 0)
            {
                profit += prices[i]-prices[i-1];
            }
        }
        
        return profit;
    }
}