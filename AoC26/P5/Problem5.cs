using System;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Text.RegularExpressions;

namespace AoC26.P5;

public partial class Problem5
{
    private static readonly List<string> Datas = InputReader.ReadInput("P5/input.txt");
    static string[] operations = Datas.First().Split(" ");

    public static void Solve1()
    {
        HashSet<int> possibleValue = [];
        possibleValue.Add(0);

        foreach (var op1 in operations)
        {
            //Do 1 item operations
            int opResult1 = DoOperation(op1, 0);
            possibleValue.Add(opResult1);
            foreach (var op2 in operations)
            {
                //Do 2 item operations
                int opResult2 = DoOperation(op2, opResult1);
                possibleValue.Add(opResult2);
                foreach (var op3 in operations)
                {
                    //Do 3 item operations
                    int opResult3 = DoOperation(op3, opResult2);
                    possibleValue.Add(opResult3);
                }
            }
        }

        int sum = 0;
        foreach (var item in possibleValue)
        {
            sum += item;
        }

        Console.WriteLine("Sum of total possible input with 3 max button click : " + sum);

    }


    public static void Solve2()
    {
        HashSet<int> possibleValue = [];

        FindAllOperationsResults(possibleValue, 0);

        int sum = 0;
        foreach (var item in possibleValue)
        {
            sum += item;
        }

        Console.WriteLine("Sum of total possible inputs with unlimited button click : " + sum);

    }

        public static void Solve2WithRegexOperationMatching()
    {
        HashSet<int> possibleValue = [];

        FindAllOperationsResultsWithRegex(possibleValue, 0);

        int sum = 0;
        foreach (var item in possibleValue)
        {
            sum += item;
        }

        Console.WriteLine("Sum of total possible inputs with unlimited button click  but this time i did it with regex : " + sum);

    }

    private static void FindAllOperationsResults(HashSet<int> possibleValues, int fromValue)
    {
        if (possibleValues.Contains(fromValue))
        {
            //This value was already reached in the past ! no need to recalculate longer this branch.
            return;
        }

        //Consider this value as already reached
        possibleValues.Add(fromValue);

        foreach (var op in operations)
        {
            //Do 1 item operations
            int opResult = DoOperation(op, fromValue);
            if (opResult <= 9999)
            {
                FindAllOperationsResults(possibleValues, opResult);
            }
        }
    }

    private static int DoOperation(string operationCode, int fromValue)
    {
        
        if (operationCode.Contains("oct"))
        {
            return int.Parse(Convert.ToString(fromValue, 8));
        }

        if (operationCode.Contains("bksp"))
        {
            return fromValue / 10;
        }

        if (operationCode.Contains('*'))
        {
            int multiplier = int.Parse(operationCode[2].ToString());
            return fromValue * multiplier;
        }

        if (operationCode.Contains('/'))
        {
            int divider = int.Parse(operationCode[2].ToString());
            return fromValue / divider;
        }

        if (operationCode.Contains("->"))
        {
            char switchFrom = operationCode[1];
            char switchTo = operationCode[4];
            return int.Parse(fromValue.ToString().Replace(switchFrom, switchTo));
        }
        int digitToAppend = int.Parse(operationCode[1].ToString());
        return fromValue * 10 + digitToAppend;

    }

    private static void FindAllOperationsResultsWithRegex(HashSet<int> possibleValues, int fromValue)
    {
        if (possibleValues.Contains(fromValue))
        {
            //This value was already reached in the past ! no need to recalculate longer this branch.
            return;
        }

        //Consider this value as already reached
        possibleValues.Add(fromValue);

        foreach (var op in operations)
        {
            //Do 1 item operations
            int opResult = DoOperationWithRegex(op, fromValue);
            if (opResult <= 9999)
            {
                FindAllOperationsResults(possibleValues, opResult);
            }
        }
    }

     private static int DoOperationWithRegex(string operationCode, int fromValue)
    {
        switch (operationCode)
        {
            case var opCode when OctRegex.IsMatch(opCode): //match [oct] only
                return int.Parse(Convert.ToString(fromValue, 8)); //Convert to octal
            case var opCode when BkspRegex.IsMatch(opCode): //match [bksp] only
                return fromValue / 10; //Remove last digit
            case var opCode when MultiplyRegex.IsMatch(opCode): //match [*<any number from 0 to 9>] only
                int multiplier = int.Parse(operationCode[2].ToString());
                return fromValue * multiplier;
            case var opCode when DivideRegex.IsMatch(opCode): //match [/<any number from 0 to 9>] only
                int divider = int.Parse(operationCode[2].ToString());
                return fromValue / divider;
            case var opCode when SwitchRegex.IsMatch(opCode): //match [<any number from 0 to 9>-><any number from 0 to 9>] only
                char switchFrom = operationCode[1];
                char switchTo = operationCode[4];
                return int.Parse(fromValue.ToString().Replace(switchFrom, switchTo));
            case var opCode when AppendRegex.IsMatch(opCode): //match [<any number from 0 to 9>] only
                int digitToAppend = int.Parse(operationCode[1].ToString());
                return fromValue * 10 + digitToAppend;
            default:
                throw new Exception("This operation does not exist " + operationCode);
        }
    }

    [GeneratedRegex(@"\[\boct\b\]")]
    private static partial Regex OctRegex { get; }

    [GeneratedRegex(@"\[\bbksp\b\]")]
    private static partial Regex BkspRegex { get; }

    [GeneratedRegex(@"\[\*[0-9]\]")]
    private static partial Regex MultiplyRegex { get; }

    [GeneratedRegex(@"\[\/[0-9]\]")]
    private static partial Regex DivideRegex { get; }

    [GeneratedRegex(@"\[[0-9]->[0-9]\]")]
    private static partial Regex SwitchRegex { get; }

    [GeneratedRegex(@"\[[0-9]\]")]
    private static partial Regex AppendRegex { get; }
}
