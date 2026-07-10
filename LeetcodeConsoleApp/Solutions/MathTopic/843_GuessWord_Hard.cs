namespace LeetcodeConsoleApp.Solutions.MathTopic;

public class GuessWord: ISolution {
    public void Run()
    {
        (string[] words, string secret)[] inputs =
        [
            //(["acckzz","ccbazz","eiowzz","abcczz"], "acckzz"),
            //(["hamada","khaled"], "hamada"),
            // ([
            //     "gaxckt", "trlccr", "jxwhkz", "ycbfps", "peayuf", "yiejjw", "ldzccp", "nqsjoa", "qrjasy", "pcldos",
            //     "acrtag", "buyeia", "ubmtpj", "drtclz", "zqderp", "snywek","caoztp","ibpghw","evtkhl","bhpfla",
            //     "ymqhxk","qkvipb","tvmued","rvbass","axeasm","qolsjg","roswcb","vdjgxx","bugbyv","zipjpc","tamszl",
            //     "osdifo","dvxlxm","iwmyfb","wmnwhe","hslnop","nkrfwn","puvgve","rqsqpq","jwoswl","tittgf","evqsqe",
            //     "aishiv","pmwovj","sorbte","hbaczn","coifed","hrctvp","vkytbw","dizcxz","arabol","uywurk","ppywdo",
            //     "resfls","tmoliy","etriev","oanvlx","wcsnzy","loufkw","onnwcy","novblw","mtxgwe","rgrdbt","ckolob",
            //     "kxnflb","phonmg","egcdab","cykndr","lkzobv","ifwmwp","jqmbib","mypnvf","lnrgnj","clijwa","kiioqr",
            //     "syzebr","rqsmhg","sczjmz","hsdjfp","mjcgvm","ajotcx","olgnfv","mjyjxj","wzgbmg","lpcnbj","yjjlwn",
            //     "blrogv","bdplzs","oxblph","twejel","rupapy","euwrrz","apiqzu","ydcroj","ldvzgq","zailgu","xgqpsr",
            //     "wxdyho","alrplq","brklfk"], "hbaczn"), // 10
            (["aaaaga","aaaaka","aaauaa","aaaaoa","aafaaa","aaaaza","aaaava","agaaaa","aaagaa","aaaaqa","aaaaca",
                "aaaaua","apaaaa","aawaaa","aaaaba","aaaqaa","aayaaa","aaaaja","aaacaa","aaayaa","aaaeaa","aavaaa",
                "aasaaa","aaaapa","aaaaxa","aeaaaa","aaxaaa","akaaaa","aaaoaa","aazaaa","anaaaa","aaaala","aaraaa",
                "aaaata","aaaaia","ajaaaa","aaaaaa","ahaaaa","aaaraa","aaaiaa","aanaaa","alaaaa","aakaaa","aiaaaa",
                "aajaaa","aaakaa","axaaaa","aaqaaa","aaamaa","aapaaa","aaafaa","aaasaa","aadaaa","amaaaa","aaaaea",
                "aabaaa","aaaama","asaaaa","acaaaa","aaiaaa","avaaaa","afaaaa","aoaaaa","aamaaa","aaaasa","aaawaa",
                "azaaaa","aataaa","aaeaaa","aaaafa","aaahaa","aaalaa","aaaana","aaanaa","aaabaa","aaaada","auaaaa",
                "aaapaa","awaaaa","ayaaaa","adaaaa","aaavaa","aagaaa","aauaaa","abaaaa","aaadaa","aqaaaa","aaaxaa",
                "aaaawa","aaajaa","araaaa","aahaaa","aaaaha","aacaaa","aaaara","aaoaaa","ataaaa","aaaaya","aalaaa",
                "aaazaa"], "aaaata"), // 30
            // (["abcdef","acdefg","adefgh","aefghi","afghij","aghijk","ahijkl","aijklm","ajklmn","aklmno",
            //     "almnoz","anopqr","azzzzz"], "azzzzz") // 10
            
        ];

        foreach ((string[] words, string secret)  in inputs)
        {
            FindSecretWord(words, new Master(secret));
        }
    }
    
    public void FindSecretWord(string[] words, Master master)
    {
        var guessResult = -1;
        var attempt = 1;
        while (guessResult != words[0].Length)
        {
            (var bestGuess, var relatedWords) = CalculateBestGuess(words); 
            Console.WriteLine($"{attempt} - BestGuess is: {bestGuess}");
            guessResult =  master.Guess(bestGuess);
            Console.WriteLine($"GuessResult is: {guessResult}");
            
            if (guessResult == 0)
            {
                var relatedKeys =  relatedWords.Keys.ToHashSet();
                relatedKeys.Add(bestGuess);
                words = RemoveFromArray(words, relatedKeys);
            }
            else if (guessResult > 0 && guessResult < words[0].Length)
            {
                var newArray = new List<string>();
                foreach (var word in relatedWords)
                {
                    if (word.Value == guessResult)
                    {
                        newArray.Add(word.Key);
                    }
                }
                words = newArray.ToArray();
            }
            attempt++;
        }
    }

    private static (string,  Dictionary<string, int>) CalculateBestGuess(string[] words)
    {
        var dict = new Dictionary<int, Dictionary<string, int>>();
        var half = words.Length/2;
        var minToHalf = half;
        var maxCommon = 0;
        var minToHalfBestIndex = 0;
        var maxCommonBestIndex = 0;
        for (var i = 0; i < words.Length; i++)
        {
            var list = new Dictionary<string, int> ();
            var commonTotal = 0;
            for (var j = 0; j < words.Length; j++)
            {
                if(i == j)  continue;
                var value = CommonLetters(words[i], words[j]);
                commonTotal += value;
                if (value > 0)
                {
                    list.Add(words[j],  value);
                }
            }
            var differenceFromHalf = half > list.Count ? half -  list.Count : list.Count - half;
            if (differenceFromHalf < minToHalf)
            {
                minToHalf = differenceFromHalf;
                minToHalfBestIndex = i;
            }

            if (commonTotal > maxCommon)
            {
                maxCommon = commonTotal;
                maxCommonBestIndex = i;
            }
            
            dict.Add(i, list);
        }

        var bestIndex = minToHalfBestIndex != 0 ? minToHalfBestIndex : maxCommonBestIndex;

        return (words[bestIndex], dict[bestIndex]);
    }
    
    private static int CommonLetters(string first, string second)
    {
        var result = 0;
        for (var i = 0; i < first.Length; i++)
        {
            if (first[i] == second[i])
            {
                result++;
            }
        }
    
        return result;
    }

    private static string[] RemoveFromArray(string[] words, HashSet<string> wordsToRemove)
    {
        var result = new List<string>();
        foreach (var word in words)
        {
            if (!wordsToRemove.Contains(word))
            {
                result.Add(word);
            }
        }
        
        return result.ToArray();
    }
}


public class Master(string secretWord) {
    public int Guess(string word)
    {
        return CommonLetters(word, secretWord);
    }
    
    private static int CommonLetters(string first, string second)
    {
        return first.Where((t, i) => t == second[i]).Count();
    }
}