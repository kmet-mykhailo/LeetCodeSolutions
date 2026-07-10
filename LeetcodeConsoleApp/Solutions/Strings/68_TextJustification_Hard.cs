namespace LeetcodeConsoleApp.Solutions.Strings;

public class TextJustification : ISolution {
    public void Run()
    {
        (string[] words, int maxWidth)[] inputs =
        [
            (["What","must","be","acknowledgment","shall","be"], 16),
            //(["This", "is", "an", "example", "of", "text", "justification."],16),
        ];

        foreach ((string[] words, int maxWidth) in inputs)
        {
            var lines  = FullJustify(words, maxWidth);
            Console.WriteLine($"{new string('-',maxWidth)}");
            foreach (var line in lines)
            {
                Console.WriteLine($"{line} {line.Length}");
            }
        }
    }
    
    public IList<string> FullJustify(string[] words, int maxWidth)
    {
        //"What","must","be","acknowledgment","shall","be"
        // 4 , 4, 2, 14, 5, 2
        // "This", "is", "an", "example", "of", "text", "justification."
        // 4, 2, 2, 7, 2, 4, 14
        int currentWidth = 0;
        int firstWordIndex = 0;
        var result = new List<string>();
        for(var i = 0; i < words.Length; i++)
        {
            var word = words[i];
            var amountOfWords = i - firstWordIndex;
            var minAmountOfSpaces = amountOfWords - 1;
            var nextCurrentWidth = currentWidth + word.Length;
            var line = string.Empty;
            if (nextCurrentWidth + minAmountOfSpaces  >= maxWidth)
            {
                var gapLength =  maxWidth - currentWidth;
                Console.WriteLine($"words width: {currentWidth}, gap: {gapLength}");
                if (amountOfWords == 1)
                {
                    result.Add(words[i-1] + new string(' ', gapLength));
                }
                else
                {
                    var minGap = gapLength / (amountOfWords - 1);
                    var gapRemains = gapLength % (amountOfWords - 1);
                    for (int j = firstWordIndex, a = gapRemains; j < i; j++, a --)
                    {
                        line += words[j];
                        if (j != i - 1)
                        {
                            line += a > 0 ? new string(' ', minGap + 1) : new string(' ', minGap);
                        }
                    }
                    result.Add(line);
                }
                firstWordIndex = i;
                currentWidth = word.Length;
                Console.WriteLine($"i: {i}, current width: {currentWidth}, '{line}' length : {line.Length}");
            }
            else
            {
                currentWidth = nextCurrentWidth;
            }
            
            if(i == words.Length - 1)
            {
                line = string.Join(' ', words[firstWordIndex..]);
                var difference = maxWidth - line.Length;
                result.Add(line+new string(' ', difference));
            }
        }

        return result;
    }
}