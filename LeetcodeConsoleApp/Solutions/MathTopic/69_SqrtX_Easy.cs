namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class SqrtX : ISolution<int,int>
{
    public int Solve(int x)
    {
        int left = 0, right = x;
        var result = 0;
        while (left <= right)
        {
            var medium = left + (right - left) / 2; 
            long square = medium * (long)medium;
            if (square > x)
            {
                right = medium - 1;
            }
            else if(square < x)
            {
                left = medium + 1;
                result = medium;
            }
            else
            {
                return medium;
            }
        }
        
        return result;
    }
}