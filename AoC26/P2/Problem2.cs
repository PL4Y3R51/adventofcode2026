using System;
using System.Runtime.ConstrainedExecution;

namespace ADC26.P2;

public class Problem2
{
    private static readonly List<char> Datas = InputReader.ReadInputPerCharacter("P2/input.txt");

    static readonly char[] InstructionLoop = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static void Solve1()
    {
        Console.WriteLine("Max default steps : " + CountTotalStepsOnPath(Datas));
    }


    public static void Solve2()
    {
        //Re arrange collection
        Console.WriteLine("Max optimized steps : " + CountTotalStepsOnPath(Datas.OrderBy(x => x, new RobotWaypointComparer()).ToList()));
    }
    private static int CountTotalStepsOnPath(List<char> path)
    {
        int totalSteps = 0;
        int previousTotalSteps = 0;

        char previousPosition = 'r';

        for (int i = 0; i < path.Count; i++)
        {
            char currentPosition = path[i];

            int previousPositionIndex = InstructionLoop.IndexOf(previousPosition);
            int currentPositionIndex = InstructionLoop.IndexOf(currentPosition);

            if (currentPositionIndex <= previousPositionIndex) currentPositionIndex += 6;

            totalSteps = currentPositionIndex - previousPositionIndex;

            if (i != 0) totalSteps += previousTotalSteps;

            previousPosition = currentPosition;
            previousTotalSteps = totalSteps;
        }

        return totalSteps;
    }
}


public class RobotWaypointComparer : IComparer<char>
{
    static readonly char[] InstructionWeightIndexBased = ['o', 'y', 'g', 'b', 'v', 'r']; //Valid only when starting from RED, for ['r', 'o', 'y', 'g', 'b', 'v'] constant order

    public int Compare(char x, char y)
    {
        //This method compare possible flags in order to sort them in this order ['r', 'o', 'y', 'g', 'b', 'v']
        return InstructionWeightIndexBased.IndexOf(y) - InstructionWeightIndexBased.IndexOf(x);
    }
}
