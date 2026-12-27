namespace LeetcodeConsoleApp;

    internal interface ISolution
    {
        public void Run();
    }

    public interface ISolution<TInput, TOutput>
    {
        TOutput Solve(TInput input);
    }

