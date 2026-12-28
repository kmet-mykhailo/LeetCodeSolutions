namespace LeetcodeConsoleApp;

    internal interface ISolution
    {
        public void Run();
    }

    public interface ISolution<in TInput, out TOutput>
    {
        TOutput Solve(TInput input);
    }

