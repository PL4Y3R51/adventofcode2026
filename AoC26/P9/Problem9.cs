using System;
using System.Diagnostics;
using System.Net.Security;
using System.Runtime;
using System.Security.Cryptography;

namespace AoC26.P9;

public class MyCustomException(string text) : Exception(text)
{
}

public class Problem9
{

    private static readonly List<string> Datas = InputReader.ReadInput("P9/input.txt");

    private static readonly char[] fromUpPossibleSpecificConnection = ['F', '7', '|'];
    private static readonly char[] fromRightPossibleSpecificConnection = ['7', 'J', '-'];
    private static readonly char[] fromDownPossibleSpecificConnection = ['J', 'L', '|'];
    private static readonly char[] fromLeftPossibleSpecificConnection = ['F', 'L', '-'];

    public static void Solve1()
    {
        char[,] data = FormatDatas();

        _ = FillDataWithKnownValues(data);

        long[,] positionFactor = new long[data.GetLength(0), data.GetLength(1)];
        for (long i = 0; i < positionFactor.GetLength(0); i++)
        {
            for (long j = 0; j < positionFactor.GetLength(1); j++)
            {
                positionFactor[i, j] = 1L + i * 1L + j * 1000L;
            }
        }

        long totalPrintTime = 0;

        for (int i = 0; i < positionFactor.GetLength(0); i++)
        {
            for (int j = 0; j < positionFactor.GetLength(1); j++)
            {
                totalPrintTime += positionFactor[i, j] * GetTimeToPrint(data[i, j]);
            }
        }

        Console.WriteLine($"It requires {totalPrintTime} microseconds to print the plate");
    }

    public static void Solve2()
    {
        char[,] data = FormatDatas();
        int numberOfDatas = data.GetLength(0) * data.GetLength(1);
        var dico = FillDataWithKnownValues(data);

        DisplayGrid(data);

        //Find first cell without data
        var (x, y) = FindFirstEmptyIndex(data);
        var potentialValuesForIndex = FindPotentialValuesForIndex(data, x, y);

        foreach (var potentialValue in potentialValuesForIndex)
        {
            char[,] cloneBeforeStep = (char[,])data.Clone();
            var cloneDico = dico.ToDictionary(entry => entry.Key,
                                              entry => entry.Value);
            data[x, y] = potentialValue;
            dico = FillDataWithKnownValues(data);
            try
            {
                data = FillDataTillComplete(data, dico);
                //If this method did not create an exception, then we have the solution !
                break;
            }
            catch (MyCustomException)
            {
                data = cloneBeforeStep;
                dico = cloneDico;
                continue;
            }
        }

        DisplayGrid(data);

        long[,] positionFactor = new long[data.GetLength(0), data.GetLength(1)];
        for (long i = 0; i < positionFactor.GetLength(0); i++)
        {
            for (long j = 0; j < positionFactor.GetLength(1); j++)
            {
                positionFactor[i, j] = 1L + i * 1L + j * 1000L;
            }
        }

        long totalPrintTime = 0;

        for (int i = 0; i < positionFactor.GetLength(0); i++)
        {
            for (int j = 0; j < positionFactor.GetLength(1); j++)
            {
                totalPrintTime += positionFactor[i, j] * GetTimeToPrint(data[i, j]);
            }
        }

        Console.WriteLine($"It requires {totalPrintTime} microseconds to print the FULL COMPLETED plate");

    }

    private static char[,] FillDataTillComplete(char[,] data, Dictionary<(int, int), char> grid)
    {
        int numberOfDatas = data.GetLength(0) * data.GetLength(1);
        var datasToVerify = grid.Where(x => x.Value != '.').ToDictionary();

        foreach (var dataToVerify in datasToVerify)
        {
            //Check datas
            int result = CountInLoop(datasToVerify);
            if (result != -1)
            {
                if (numberOfDatas - CountObstructedCells(data) == result)
                {
                    //If the closed loop is the size of all datas minus #, then we are good
                    return data;
                }
                else
                {
                    //If the closed loop is smaller, we are wrong, so we must take a step back
                    throw new MyCustomException("Closed Loop in system");
                }
            }
            else
            {
                //If there si no closed loop, we continue with next, untill we have ensured all datas are not froming a loop
                var (x, y) = FindFirstEmptyIndex(data);
                var potentialValuesForIndex = FindPotentialValuesForIndex(data, x, y);

                foreach (var potentialValue in potentialValuesForIndex)
                {
                    char[,] cloneBeforeStep = (char[,])data.Clone();
                    var cloneDico = grid.ToDictionary(entry => entry.Key,
                                                      entry => entry.Value);
                    data[x, y] = potentialValue;
                    grid = FillDataWithKnownValues(data);
                    try
                    {
                        return FillDataTillComplete(data, grid);
                    }
                    catch (MyCustomException)
                    {
                        data = cloneBeforeStep;
                        grid = cloneDico;
                        continue;
                    }
                }
            }
        }
        throw new UnreachableException("This place si supposed to be unreacheable");
    }

    private static int CountInLoop(Dictionary<(int, int), char> grid)
    {
        //We start from this index
        var previousElement = grid.First();
        var goal = grid.Count - grid.Count(x => x.Value == '#');

        (int x, int y) from = previousElement.Key;
        Dictionary<(int, int), char> alreadyCheckedThisRun = [];
        bool loopDetected = false;

        while (alreadyCheckedThisRun.Count != goal)
        {
            var initialElement = previousElement;
            alreadyCheckedThisRun.TryAdd(previousElement.Key, previousElement.Value);

            Dictionary<(int, int), char> alreadyCheckedBranch1 = [];
            alreadyCheckedBranch1.TryAdd(previousElement.Key, previousElement.Value);

            (int, int) neighborToGo1 = (0, 0);
            if (previousElement.Value == 'L') neighborToGo1 = (from.x, from.y + 1);
            if (previousElement.Value == 'J') neighborToGo1 = (from.x, from.y - 1);
            if (previousElement.Value == 'F') neighborToGo1 = (from.x, from.y + 1);
            if (previousElement.Value == '7') neighborToGo1 = (from.x, from.y - 1);
            if (previousElement.Value == '|') neighborToGo1 = (from.x + 1, from.y);
            if (previousElement.Value == '-') neighborToGo1 = (from.x, from.y + 1);

            while (grid.TryGetValue(neighborToGo1, out var val))
            {
                alreadyCheckedBranch1.TryAdd(neighborToGo1, val);
                alreadyCheckedThisRun.TryAdd(neighborToGo1, val);
                from = neighborToGo1;


                if (val == 'L') neighborToGo1 = (from.x, from.y + 1);
                if (val == 'J') neighborToGo1 = (from.x, from.y - 1);
                if (val == 'F') neighborToGo1 = (from.x, from.y + 1);
                if (val == '7') neighborToGo1 = (from.x, from.y - 1);
                if (val == '|') neighborToGo1 = (from.x + 1, from.y);
                if (val == '-') neighborToGo1 = (from.x, from.y + 1);

                if (alreadyCheckedBranch1.TryGetValue(neighborToGo1, out _))
                {
                    if (val == 'J') neighborToGo1 = (from.x - 1, from.y);
                    if (val == 'L') neighborToGo1 = (from.x - 1, from.y);
                    if (val == 'F') neighborToGo1 = (from.x + 1, from.y);
                    if (val == '7') neighborToGo1 = (from.x + 1, from.y);
                    if (val == '|') neighborToGo1 = (from.x - 1, from.y);
                    if (val == '-') neighborToGo1 = (from.x, from.y - 1);
                }

                if (alreadyCheckedBranch1.TryGetValue(neighborToGo1, out _))
                {
                    //We have reached the end of a line
                    loopDetected = true;
                    break;
                }
            }

            previousElement = initialElement;
            from = initialElement.Key;

            Dictionary<(int, int), char> alreadyCheckedBranch2 = [];
            alreadyCheckedBranch2.TryAdd(previousElement.Key, previousElement.Value);

            //we need to ensure we didnt just do a step back. 
            (int, int) neighborToGo2 = (0, 0);

            if (previousElement.Value == 'L') neighborToGo2 = (from.x - 1, from.y);
            if (previousElement.Value == 'J') neighborToGo2 = (from.x - 1, from.y);
            if (previousElement.Value == 'F') neighborToGo2 = (from.x + 1, from.y);
            if (previousElement.Value == '7') neighborToGo2 = (from.x + 1, from.y);
            if (previousElement.Value == '|') neighborToGo2 = (from.x - 1, from.y);
            if (previousElement.Value == '-') neighborToGo2 = (from.x, from.y - 1);

            while (grid.TryGetValue(neighborToGo2, out var val))
            {
                alreadyCheckedBranch2.TryAdd(neighborToGo2, val);
                alreadyCheckedThisRun.TryAdd(neighborToGo2, val);
                from = neighborToGo2;

                if (val == 'L') neighborToGo2 = (from.x, from.y + 1);
                if (val == 'J') neighborToGo2 = (from.x, from.y - 1);
                if (val == 'F') neighborToGo2 = (from.x, from.y + 1);
                if (val == '7') neighborToGo2 = (from.x, from.y - 1);
                if (val == '|') neighborToGo2 = (from.x + 1, from.y);
                if (val == '-') neighborToGo2 = (from.x, from.y + 1);

                if (alreadyCheckedBranch2.TryGetValue(neighborToGo2, out _))
                {
                    if (val == 'J') neighborToGo2 = (from.x - 1, from.y);
                    if (val == 'L') neighborToGo2 = (from.x - 1, from.y);
                    if (val == 'F') neighborToGo2 = (from.x + 1, from.y);
                    if (val == '7') neighborToGo2 = (from.x + 1, from.y);
                    if (val == '|') neighborToGo2 = (from.x - 1, from.y);
                    if (val == '-') neighborToGo2 = (from.x, from.y - 1);
                }
            }

            if (loopDetected)
            {
                break;
            }
            else
            {
                previousElement = grid.FirstOrDefault(x => !alreadyCheckedThisRun.Contains(x) && x.Value != '#');
                from = previousElement.Key;
            }
        }

        return loopDetected ? alreadyCheckedThisRun.Count : -1;
    }

    private static (int x, int y) FindFirstEmptyIndex(char[,] grid)
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == '.')
                {
                    return (i, j);
                }
            }
        }

        return (-1, -1);
    }

    private static int CountObstructedCells(char[,] grid)
    {
        int count = 0;
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == '#')
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static List<char> FindPotentialValuesForIndex(char[,] grid, int i, int j)
    {
        char[] neighbor = GetNeighbor(i, j, grid);

        //Count if the "potential connection" amount is exactly 2.
        bool[] countAvailable = [false, false, false, false];
        bool[] countSpecificallyAvailable = [false, false, false, false];

        if (fromUpPossibleSpecificConnection.Contains(neighbor[0])) countSpecificallyAvailable[0] = true;
        if (fromRightPossibleSpecificConnection.Contains(neighbor[1])) countSpecificallyAvailable[1] = true;
        if (fromDownPossibleSpecificConnection.Contains(neighbor[2])) countSpecificallyAvailable[2] = true;
        if (fromLeftPossibleSpecificConnection.Contains(neighbor[3])) countSpecificallyAvailable[3] = true;

        if (neighbor[0] == '.' || fromUpPossibleSpecificConnection.Contains(neighbor[0])) countAvailable[0] = true;
        if (neighbor[1] == '.' || fromRightPossibleSpecificConnection.Contains(neighbor[1])) countAvailable[1] = true;
        if (neighbor[2] == '.' || fromDownPossibleSpecificConnection.Contains(neighbor[2])) countAvailable[2] = true;
        if (neighbor[3] == '.' || fromLeftPossibleSpecificConnection.Contains(neighbor[3])) countAvailable[3] = true;

        //Define possible values for actual spot.
        List<char> potentialValuesForCurrentDataIndex = [];

        if (countSpecificallyAvailable[0]) potentialValuesForCurrentDataIndex.AddRange(fromDownPossibleSpecificConnection);
        if (countSpecificallyAvailable[1]) potentialValuesForCurrentDataIndex.AddRange(fromLeftPossibleSpecificConnection);
        if (countSpecificallyAvailable[2]) potentialValuesForCurrentDataIndex.AddRange(fromUpPossibleSpecificConnection);
        if (countSpecificallyAvailable[3]) potentialValuesForCurrentDataIndex.AddRange(fromRightPossibleSpecificConnection);

        if (!countAvailable[0]) fromDownPossibleSpecificConnection.ToList().ForEach(x => potentialValuesForCurrentDataIndex.Remove(x));
        if (!countAvailable[1]) fromLeftPossibleSpecificConnection.ToList().ForEach(x => potentialValuesForCurrentDataIndex.Remove(x));
        if (!countAvailable[2]) fromUpPossibleSpecificConnection.ToList().ForEach(x => potentialValuesForCurrentDataIndex.Remove(x));
        if (!countAvailable[3]) fromRightPossibleSpecificConnection.ToList().ForEach(x => potentialValuesForCurrentDataIndex.Remove(x));

        return potentialValuesForCurrentDataIndex;
    }

    private static long GetTimeToPrint(char c)
    {
        return c switch
        {
            '|' => 2L,
            '-' => 3L,
            'F' => 5L,
            '7' => 7L,
            'L' => 11L,
            'J' => 13L,
            _ => 0L
        };
    }

    private static char[] GetNeighbor(int i, int j, char[,] data)
    {
        //will go [UP, RIGHT, DOWN, LEFT]
        char[] neighbor =
        [
            //Find up
            i == 0 ? '#' : data[i - 1, j],
            //Find right
            j == data.GetLength(1) - 1 ? '#' : data[i, j + 1],
            //Find down
            i == data.GetLength(0) - 1 ? '#' : data[i + 1, j],
            //Find left
            j == 0 ? '#' : data[i, j - 1],
        ];

        return neighbor;
    }

    private static char[,] FormatDatas()
    {
        char[,] result = new char[Datas.Count, Datas[0].Length];
        for (int i = 0; i < result.GetLength(0); i++)
        {
            for (int j = 0; j < result.GetLength(1); j++)
            {
                result[i, j] = Datas[i][j];
            }
        }
        return result;
    }

    private static Dictionary<(int, int), char> FillDataWithKnownValues(char[,] data)
    {
        Dictionary<(int, int), char> dico = [];
        int linkCreated = 0;
        do
        {
            linkCreated = 0;
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    //Check if a connection can be made
                    if (data[i, j] == '.')
                    {
                        //For a connexion to be possible, there must be only 2 links
                        //We consider all "out of the box" as # (obstruction)
                        char[] neighbor = GetNeighbor(i, j, data);

                        //Count if the "potential connection" amount is exactly 2.
                        bool[] countAvailable = [false, false, false, false];
                        bool[] countSpecificallyAvailable = [false, false, false, false];

                        if (fromUpPossibleSpecificConnection.Contains(neighbor[0])) countSpecificallyAvailable[0] = true;
                        if (fromRightPossibleSpecificConnection.Contains(neighbor[1])) countSpecificallyAvailable[1] = true;
                        if (fromDownPossibleSpecificConnection.Contains(neighbor[2])) countSpecificallyAvailable[2] = true;
                        if (fromLeftPossibleSpecificConnection.Contains(neighbor[3])) countSpecificallyAvailable[3] = true;

                        if (neighbor[0] == '.' || fromUpPossibleSpecificConnection.Contains(neighbor[0])) countAvailable[0] = true;
                        if (neighbor[1] == '.' || fromRightPossibleSpecificConnection.Contains(neighbor[1])) countAvailable[1] = true;
                        if (neighbor[2] == '.' || fromDownPossibleSpecificConnection.Contains(neighbor[2])) countAvailable[2] = true;
                        if (neighbor[3] == '.' || fromLeftPossibleSpecificConnection.Contains(neighbor[3])) countAvailable[3] = true;

                        //Check if there is a single possible link between 2 available wires
                        if (countAvailable.Count(x => x) == 2 || countSpecificallyAvailable.Count(x => x) == 2)
                        {
                            //There is only 2 possible connection
                            if (countAvailable[0] && countAvailable[1]) data[i, j] = 'L';
                            if (countAvailable[0] && countAvailable[2]) data[i, j] = '|';
                            if (countAvailable[0] && countAvailable[3]) data[i, j] = 'J';
                            if (countAvailable[1] && countAvailable[2]) data[i, j] = 'F';
                            if (countAvailable[1] && countAvailable[3]) data[i, j] = '-';
                            if (countAvailable[2] && countAvailable[3]) data[i, j] = '7';
                            linkCreated++;
                        }

                        //We still need to check if the connexion is "forced" by two incomming wires, even if they are more free points around the wire
                        if (countSpecificallyAvailable.Count(x => x) == 2)
                        {
                            //There is only 2 possible connection
                            if (countSpecificallyAvailable[0] && countSpecificallyAvailable[1]) data[i, j] = 'L';
                            if (countSpecificallyAvailable[0] && countSpecificallyAvailable[2]) data[i, j] = '|';
                            if (countSpecificallyAvailable[0] && countSpecificallyAvailable[3]) data[i, j] = 'J';
                            if (countSpecificallyAvailable[1] && countSpecificallyAvailable[2]) data[i, j] = 'F';
                            if (countSpecificallyAvailable[1] && countSpecificallyAvailable[3]) data[i, j] = '-';
                            if (countSpecificallyAvailable[2] && countSpecificallyAvailable[3]) data[i, j] = '7';
                            linkCreated++;
                        }
                    }
                    if (dico.TryGetValue((i, j), out _))
                    {
                        dico[(i, j)] = data[i, j];
                    }
                    else
                    {
                        dico.Add((i, j), data[i, j]);
                    }
                }
            }
        } while (linkCreated > 0);

        return dico;
    }

    public static void DisplayGrid(char[,] grid)
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                Console.Write(grid[i, j]);
            }
            Console.WriteLine();
        }
    }
}
