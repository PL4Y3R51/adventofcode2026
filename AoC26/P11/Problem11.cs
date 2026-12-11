using System;
using System.ComponentModel.DataAnnotations;

namespace AoC26.P11;

public class Problem11
{

    private static readonly List<string> Datas = InputReader.ReadInput("P11/input.txt");

    public static void Solve1()
    {
        Acumulator acc = new(2026L);

        foreach (var instruction in Datas)
        {
            acc.TryInstruction(instruction);
        }

        Console.WriteLine($"The accumulator value is {acc.Acc}");
    }

    public static void Solve2()
    {
        Datas.Reverse();

        HashSet<long> result = [2026];
        HashSet<long> newResult = [];

        foreach (var instruction in Datas)
        {
            foreach (var item in result)
            {
                AntiAcumulator.InvertInstruction(instruction, item).ForEach(x => newResult.Add(x));
            }
            result = [..newResult.Where(x => x > int.MaxValue || x < int.MinValue)];
            result = [..newResult.Where(x => x > int.MaxValue || x < int.MinValue)];
            newResult = [];
        }
        System.Console.WriteLine(result.Count);
        System.Console.WriteLine($"Min : {result.Min()}");
        System.Console.WriteLine($"Max : {result.Max()}");

        System.Console.WriteLine($"All possible values are : {string.Join(", ", result)}");

        Console.WriteLine($"The locations IDs count : {result.Count}");
    }
}

public static class AntiAcumulator
{
    public static List<long> InvertInstruction(string instruction, long currentAccValue)
    {
        var inst = instruction.Split(' ');

        List<long> result = []; 

        if(inst.Length > 5)
        {
            var sign = inst[7];
            var value = inst[8];

            //This instruction is conditionnal, so we need to check if it should be considered.
            //I think it shouldnt always be considered. 
            //We try to do 

            var instructionEssay = ExecuteInverseInstruction(string.Join(" ", inst.Take(5)), currentAccValue);

            if(sign == "<")
            {
                if(instructionEssay < long.Parse(value))
                {
                    result.Add(instructionEssay);
                } 
                if(currentAccValue >= long.Parse(value))
                {
                    result.Add(currentAccValue);    
                }
            }
            else
            {
                if(instructionEssay > long.Parse(value))
                {
                    result.Add(instructionEssay);
                }
                if(currentAccValue <= long.Parse(value))
                {
                result.Add(currentAccValue);    
                }
            }
        }
        else
        {
            result.Add(ExecuteInverseInstruction(instruction, currentAccValue));
        }

        return result;
    }

    private static long ExecuteInverseInstruction(string instruction, long currentAccValue)
    {
        var inst = instruction.Split(' ');

        var opp1 = inst[2];
        var sign = inst[3];
        var opp2 = inst[4];

        if(opp1 == "acc")
        {
            if(sign == "+")
            {
                currentAccValue -= long.Parse(opp2);
            } 
            else
            {
                currentAccValue += long.Parse(opp2);
            }
        } 
        else
        {
            if(sign == "+")
            {
                currentAccValue += long.Parse(opp1);
            } 
            else
            {
                currentAccValue = long.Parse(opp1) - currentAccValue;
            }
        }

        return currentAccValue;
    }
}


public class Acumulator(long acc)
{
    public long Acc { get; private set; } = acc;

    public void TryInstruction(string instruction)
    {
        var inst = instruction.Split(' ');

        if(inst.Length > 5)
        {
            //This instruction is conditionnal
            var sign = inst[7];
            var value = inst[8];
            if(sign == "<")
            {
                if(this.Acc < long.Parse(value))
                {
                    ExecuteInstruction(string.Join(" ", inst.Take(5)));
                }
            }
            else
            {
                if(this.Acc > long.Parse(value))
                {
                    ExecuteInstruction(string.Join(" ", inst.Take(5)));
                }
            }
        } 
        else
        {
            ExecuteInstruction(instruction);
        }
        System.Console.WriteLine(instruction + " --> " + this.Acc);
    }

    private void ExecuteInstruction(string instruction)
    {
        var inst = instruction.Split(' ');

        var opp1 = inst[2];
        var sign = inst[3];
        var opp2 = inst[4];

        if(opp1 == "acc")
        {
            if(sign == "+")
            {
                this.Acc += long.Parse(opp2);
            } 
            else
            {
                this.Acc -= long.Parse(opp2);
            }
        } 
        else
        {
            if(sign == "+")
            {
                this.Acc = long.Parse(opp1) + this.Acc;
            } 
            else
            {
                this.Acc = long.Parse(opp1) - this.Acc;
            }
        }
    }
}
