using LeetcodeConsoleApp.Solutions.MathTopic;

namespace LeetcodeConsoleApp.Tests.Solutions;

public class SqrtXSolutionsTests
{
    //private readonly SqrtX solution = new();
    private readonly SqrtXVersion2 solution = new();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(4, 2)]
    [InlineData(8, 2)]
    [InlineData(2147483647, 46340)]
    public void Solve_SqrtX_ReturnCorrectResults(int input, int expected)
    {
        // Act
        var result = solution.Solve(input);
        
        //Assert
        Assert.Equal(expected, result);
    }
}