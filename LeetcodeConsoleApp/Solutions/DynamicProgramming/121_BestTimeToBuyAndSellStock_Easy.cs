namespace LeetcodeConsoleApp.Solutions.DynamicProgramming;

public class BestTimeToBuyAndSellStock : ISolution {
    
    public void Run()
    {
        int[][] inputs = [
            //[1, 0, 2, 4],
            [7,1,5,3,6,4], // 5
            //[7,6,4,3,1] // 0
        ];

        foreach (var input in inputs)
        {
            var result = MaxProfit2(input);
            Console.WriteLine(result);
        }
    }

    public int MaxProfit(int[] prices)
    {
        int min = int.MaxValue;
        int max = 0;
        for (int i = 0; i < prices.Length; i++)
        {
            if (min > prices[i])
            {
                min = prices[i];
            }
            var currentProfit = prices[i] - min;
            if (currentProfit > max)
            {
                max = currentProfit;
            }
        }
        return max;
    }

    public int MaxProfit2(int[] prices)
    {
        int minPrice = int.MaxValue;
        int maxProfit = 0;
        
        for (int i = 0; i < prices.Length; i++) {
            if (prices[i] < minPrice) {
                minPrice = prices[i];
            }
            
            int profit = prices[i] - minPrice;
            if (profit > maxProfit) {
                maxProfit = profit;
            }
        }
        
        return maxProfit;
    }
    public int MaxProfit1(int[] prices)
    {
        var sum = 0;
        var max = 0;
        for (int i = 1; i < prices.Length; i++)
        {
            var diff = prices[i] - prices[i - 1];
            if (sum + diff > 0)
            {
                sum += diff;
                if (sum > max)
                {
                    max = sum;
                }
            }
            else
            {
                sum = 0;
            }
        }
        
        return max;
    }

}