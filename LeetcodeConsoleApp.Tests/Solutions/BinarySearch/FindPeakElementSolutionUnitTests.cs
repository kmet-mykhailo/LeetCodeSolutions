using LeetcodeConsoleApp.Solutions.BinarySearch;

namespace LeetcodeConsoleApp.Tests.Solutions.BinarySearch;

public class FindPeakElementSolutionUnitTests
{
    //private readonly FindPeakElementSolution solution = new();
    private readonly FindPeakElementSolutionV2 solution = new();
    
    [Theory]
    [InlineData(new[] {1,2,3,4,2}, 3)]
    [InlineData(new[] {1,2,3,2,1}, 2)]
    [InlineData(new[] {1,2,3,4}, 3)]
    [InlineData(new[] {4,3,2,1}, 0)]
    [InlineData(new[] {1}, 0)]
    [InlineData(new[] {1, 2}, 1)]
    public void Solve_SqrtX_ReturnCorrectResults(int[] input, int expected)
    {
        // Act
        var result = solution.Solve(input);
        
        //Assert
        Assert.Equal(expected, result);
    }
}