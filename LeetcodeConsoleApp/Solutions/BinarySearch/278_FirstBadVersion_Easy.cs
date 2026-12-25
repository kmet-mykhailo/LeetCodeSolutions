namespace LeetcodeConsoleApp.Solutions.BinarySearch;

public class FirstBadVersionSolution : VersionControl, ISolution {
    public void Run()
    {
        (int n, int bad)[] inputs = [(3, 2)];
        foreach ((var n, var bad)  in inputs)
        {
            SetVersion(n, bad);
            var result = FirstBadVersion(n);
            Console.WriteLine($"Result {result}, expected {bad}");
        }
    }
    
    public int FirstBadVersion(int n) {
        var good = 0;
        var bad = n + 1;
        while(bad - good > 1){
            var candidate = good + (bad - good)/2;
            if(IsBadVersion(candidate)) {
                bad = candidate;
            } else{
                good  = candidate;
            }
        }

        return bad;
    }
}

public class VersionControl
{
    private bool[] _versions = [];

    protected bool IsBadVersion(int version)
    {
        return _versions[version];
    }

    protected void SetVersion(int total, int version)
    {
        _versions = new bool[total+1];
        _versions[0] = false;
        for (var i = 1; i < total+1; i++)
        {
            if(i<version)
                _versions[i] = false;
            else
                _versions[i] = true;
        }
    }

}