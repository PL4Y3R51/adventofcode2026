using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text;

namespace AoC26.P8;

public class Problem8
{

    private static readonly List<string> Datas = InputReader.ReadInput("P8/input.txt");
    private static readonly string seed = Datas[0][Datas[0].LastIndexOfAnyWhiteSpace()..].Trim();
    private static readonly int pwStart = int.Parse(Datas[1][Datas[1].LastIndexOfAnyWhiteSpace()..].Trim());
    private static readonly int pwLength = int.Parse(Datas[2][Datas[2].LastIndexOfAnyWhiteSpace()..].Trim());
    public static void Solve1()
    {
        string passPasswordWord = seed;
        int stepNumber = 1;
        while (passPasswordWord.Length < pwStart + pwLength)
        {
            var aboutToBeCopied = passPasswordWord.Substring(stepNumber - 1, stepNumber);
            aboutToBeCopied = string.Concat(aboutToBeCopied.Reverse());
            passPasswordWord += aboutToBeCopied;
            stepNumber++;
        }
        Console.WriteLine("Pass Password Word is : " + passPasswordWord.Substring(pwStart - 1, pwLength));
    }

    public static void Solve2()
    {
        int stepNumberForPrevision = 0;
        long bigPwStart = 100000000000000L + pwStart;
        //long bigPwStart = pwStart;
        long findPrevisionRunCount = bigPwStart;

        while (findPrevisionRunCount > 0)
        {
            stepNumberForPrevision++;
            findPrevisionRunCount -= stepNumberForPrevision;
        }

        int previsionnedRun = stepNumberForPrevision;

        List<char> start = [.. seed.ToCharArray()]; //will be from length (stepNumber * 2) -1, minimal necessary to build the end of the line at pwStart
        int stepNumber = 1;

        //build the entire start string we will need
        while (start.Count < (previsionnedRun * 2) - 1)
        {
            var aboutToBeCopied = start.GetRange(stepNumber - 1, stepNumber);
            aboutToBeCopied.Reverse();
            start.AddRange(aboutToBeCopied);
            stepNumber++;
        }
        
        var endArray = start.GetRange(previsionnedRun - 1, previsionnedRun);
        endArray.Reverse();

        Console.WriteLine("Pass Password Word is : " + string.Concat(endArray.GetRange(previsionnedRun + ((int) findPrevisionRunCount - seed.Length) - 1, pwLength)));
    }
}

