namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class IntegerToRoman : ISolution {
    public void Run()
    {
        int[] inputs = [
            //3749, //"MMMDCCXLIX"
            58, // "LVIII"
        ];
        foreach (var input in inputs)
        {
            var result = IntToRoman(input);
            Console.WriteLine(result);
        }
    }
    
    public string IntToRoman(int num)
    {
        int[] dividers = [1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1];
        var result = "";
        foreach (var divider in dividers)
        {
            var value = num / divider;
            if (value > 0)
            {
                result+=IntToRomanChar(divider, value);
            }
            num %= divider;
        }
        
        return result;
    }

    private static string IntToRomanChar(int num, int amount)
    {
        var result = "";
        var value = num switch
        {
            1000 => "M", 
            900 => "CM", 
            500 => "D",
            400 => "CD",
            100 => "C", 
            90 => "XC", 
            50 => "L", 
            40 => "XL", 
            10 => "X", 
            9 => "IX", 
            5 => "V", 
            4 => "IV",
            1 => "I",
            _ => throw new ArgumentOutOfRangeException(nameof(num), num, null)
        };
        for (var i = 0; i < amount; i++)
        {
            result+=value;
        }
        
        return result;
    }
}