namespace LeetcodeConsoleApp.Solutions.HashTable;

public class HappyNumber: ISolution {
    public void Run()
    {
        int[] inputs = [
            //19, 
            2];
        foreach (var input in inputs)
        {
            var result = IsHappy(input);
            Console.WriteLine("Is Happy: {0}", result);
        }
    }
    
    public bool IsHappy(int n)
    {
        var nextN = 0;
        var processedNumbers = new HashSet<int>();
        while (nextN != 1)
        {
            nextN = 0;
            while (n > 0)
            {
                var temp = n % 10;
                nextN += temp * temp;
                n /= 10;
            }

            if (!processedNumbers.Add(nextN))
            {
                return false;
            }
            n =  nextN;
        }
        
        return true;
    }
}