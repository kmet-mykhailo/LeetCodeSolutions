namespace LeetcodeConsoleApp.Solutions.Strings;

public class ZigzagConversion : ISolution {
    public void Run()
    {
        (string s, int numRows)[] inputs = [
            ("A", 1),
            ("PAYPALISHIRING", 4), // PIN ALSIG YAHR PI
            ("PAYPALISHIRING", 3) //  PAHN APLSIIG YIR
        ];
        foreach ((string s, int numRows)  in inputs)
        {
            var result = Convert(s, numRows);
            Console.WriteLine($"Result: {result}");
        }
    }
    // P A Y  P A L I S H I  R I  N  G
    // 0 1 2  3 4 5 6 7 8 9 10 11 12 13
    // P I N    A L S I G    Y A H  R  P  I
    // 0 6 12   1 5 7 11 13 
    public string Convert(string s, int numRows)
    {
        if(s.Length <= numRows || s.Length < 3 || numRows < 2) return s;
        var resultIndex = 0;
        var result = new char[s.Length];
        var jump = numRows * 2 - 2;
        
        for (var row = 0; row < numRows; row++)
        {
            var index = row;
            var intermediateIndex = jump - row;
            while (index < s.Length)
            {
                result[resultIndex++] = s[index];
                index += jump;
                if (row ==0 || row == numRows-1 || intermediateIndex >= s.Length) continue;
                result[resultIndex++] = s[intermediateIndex];
                intermediateIndex+=jump;
            }
        }
        
        return new string(result);
    }
}