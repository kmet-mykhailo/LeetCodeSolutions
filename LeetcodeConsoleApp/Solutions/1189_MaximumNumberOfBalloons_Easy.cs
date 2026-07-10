namespace LeetcodeConsoleApp.Solutions;

public class MaximumNumberOfBalloons: ISolution{
    public void Run()
    {
        string[] inputs = [
            "loonbalxballpoon"
        ];
        foreach (var input in inputs)
        {
            var result = MaxNumberOfBalloons(input);
            Console.WriteLine(result);
        }
    }
    
    public int MaxNumberOfBalloons(string text)
    {
        var balloon ="balloon";
        var balloonChars = Counter(balloon);
        var chars = Counter(text);

        var result = text.Length/ balloon.Length;
        foreach (var balloonChar in balloonChars)
        {
            var value = chars.GetValueOrDefault(balloonChar.Key) / balloonChar.Value;
            result = value < result ? value : result;
        }
        return result;
    }

    private Dictionary<char, int> Counter(string text)
    {
        var chars = new Dictionary<char, int>();
        foreach (var c in text)
        {
            if (!chars.TryAdd(c, 1))
            {
                chars[c]++;
            }
        }
        
        return chars;
    }
}