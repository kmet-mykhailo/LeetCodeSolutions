namespace LeetcodeConsoleApp.Solutions.Greedy;

public class GasStation : ISolution {
    public void Run()
    {
        (int[] gas, int[] cost)[] inputs = [
            ([1,2,3,4,5], [3,4,5,1,2]),
            ([5,8,2,8], [6,5,6,6]),
            ([2,3,4], [3,4,3])
        ];
        foreach ((int[] gas, int[] cost)  in inputs)
        {
            var index  = CanCompleteCircuit(gas, cost);
            Console.WriteLine("Index: {0}", index);
        }
    }
    // calculate total to understand  if it is possible to do a circuit 
    // if difference is bigger than zero and 
    
    public int CanCompleteCircuit(int[] gas, int[] cost)
    {
        var startIndex = - 1;
        var total = 0;
        var currentAmountOfGasInTank = 0;
        for (var index = 0; index < gas.Length; index++)
        {
            var diff = gas[index] - cost[index];
            total += diff;
            currentAmountOfGasInTank += diff;
            
            if(currentAmountOfGasInTank < 0)
            {
                currentAmountOfGasInTank = 0;
                startIndex = index + 1;
            }
        }
        
        return total >= 0 ? startIndex : -1;
    }
}