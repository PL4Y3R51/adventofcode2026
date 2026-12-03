using System;
using System.Data;

namespace AoC26.P1;

public static class Problem1
{
    private static readonly List<string> Datas = InputReader.ReadInput("P1/input.txt");

    public static void Solve1()
    {
        var dico = Datas.CountBy(x => x);
        var top3 = dico.OrderByDescending(x => x.Value).Take(3);

        ProductAndDisplay(top3);
    }

    public static void Solve2()
    {
        var dico = Datas.CountBy(x => x);
        var top3 = dico.OrderBy(x => x.Value).Take(3);

        ProductAndDisplay(top3);
    }

    private static void ProductAndDisplay(IEnumerable<KeyValuePair<string, int>> top3)
    {
        int product = 1;
        foreach (var item in top3)
        {
            Console.WriteLine(item.Key + " -> " + item.Value + " occurences");
            product *= int.Parse(item.Key);
        }

        Console.WriteLine("Total : " + product);
    }
}

public class ProblemSolver1 : ProblemSolverBase
{
    private readonly Dictionary<string, int> datas = [];
    private IEnumerable<KeyValuePair<string, int>> top3 = [];
    private int product = 1;

    public ProblemSolver1() : base("P1/input.txt")
    {
    }

    public override void InputTreament(string input)
    {
        if (datas.TryGetValue(input, out int value))
        {
            datas[input] = ++value;
        }
        else
        {
            datas.Add(input, 1);
        }
    }

    public override void FinalTreatment()
    {
        top3 = datas.OrderBy(x => x.Value).Take(3);
        foreach (var item in top3)
        {
            product *= int.Parse(item.Key);
        }
    }

    public override void DisplayAnswers()
    {
        foreach (var item in top3)
        {
            Console.WriteLine(item.Key + " -> " + item.Value + " occurences");
        }

        Console.WriteLine("Total : " + product);
    }
}
