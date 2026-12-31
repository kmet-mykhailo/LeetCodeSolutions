using LeetcodeConsoleApp.Solutions.Backtracking;

namespace LeetcodeConsoleApp.Tests.Solutions.Backtracking;

public class NQueensSolutionTests
{
    private readonly NQueensSolution solution = new NQueensSolution();

    [Theory]
    [InlineData(4, ".Q..,...Q,Q...,..Q.|..Q.,Q...,...Q,.Q..")]
    public void Solve_ReturnCorrectSolution(int n, string expected)
    {
        // Act
        var result = solution.Solve(n);
        
        // Assert
        Assert.Equal(expected, string.Join("|", result.Select(x => string.Join(",", x))));
    }
}