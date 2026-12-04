using System;
using System.Data;

namespace AoC26.P3;

public class Problem3Animate
{
    private static readonly List<string> Datas = InputReader.ReadInput("P3/input.txt");

    public static async Task Solve1()
    {
        char[][] formattedDatas = FormatInput(Datas);
        ConsoleColor[][] foregroundBuffer = new ConsoleColor[formattedDatas.Length][];
        ConsoleColor[][] backgroundBuffer = new ConsoleColor[formattedDatas.Length][];
        ConsoleColor[][] resetColor = new ConsoleColor[formattedDatas.Length][];

        for (int i = 0; i < backgroundBuffer.Length; i++)
        {
            resetColor[i] = new ConsoleColor[formattedDatas.Length];
            foregroundBuffer[i] = new ConsoleColor[formattedDatas.Length];
            for (int j = 0; j < resetColor[i].Length; j++)
            {
                resetColor[i][j] = ConsoleColor.White;
            }
        }
        backgroundBuffer = [.. resetColor];

        await RefreshDisplay(formattedDatas, backgroundBuffer, foregroundBuffer);

        int count = 0;

        for (int i = 0; i < formattedDatas.Length; i++)
        {
            for (int j = 0; j < formattedDatas[i].Length; j++)
            {
                if (formattedDatas[i][j] == '#')
                {
                    backgroundBuffer[i][j] = ConsoleColor.Green;
                    await RefreshDisplay(formattedDatas, backgroundBuffer, foregroundBuffer);
                    for (int k = j + 1; k < formattedDatas[i].Length; k++)
                    {
                        if (formattedDatas[i][k] == '#')
                        {
                            backgroundBuffer[i][k] = ConsoleColor.Yellow;
                            await RefreshDisplay(formattedDatas, backgroundBuffer, foregroundBuffer);
                            //Potential square detected
                            count += TrySquareByVectorisation(formattedDatas, (i, j), (i, k));
                        }
                    }
                    backgroundBuffer = [.. resetColor];
                    await RefreshDisplay(formattedDatas, backgroundBuffer, foregroundBuffer);
                }
            }
        }

        Console.WriteLine(count);

    }

    private static async Task RefreshDisplay(char[][] data, ConsoleColor[][] bg, ConsoleColor[][] fg)
    {
        for (int row = 0; row < bg.Length; row++)
        {
            for (int col = 0; col < bg[row].Length; col++)
            {
                if (bg[row][col] != fg[row][col])
                {
                    Console.SetCursorPosition(col, row);
                    ColoredConsoleWriter.WriteColored(data[row][col].ToString(), bg[row][col]);
                    fg[row][col] = bg[row][col];
                }
            }
        }
        await Task.Delay(100);
    }

    private static char[][] FormatInput(List<string> list)
    {
        var result = new char[Datas.Count][];
        for (int i = 0; i < Datas.Count; i++)
        {
            result[i] = Datas[i].ToCharArray();
        }
        return result;
    }

    private static int TrySquareByVectorisation(char[][] forest, (int, int) topLeftPoint, (int, int) topRightPoint)
    {
        (int, int) vectorValue = (topRightPoint.Item1 - topLeftPoint.Item1, topRightPoint.Item2 - topLeftPoint.Item2); //vector between 2 top points (TL -> TR)
        (int, int) rotatedVector = (vectorValue.Item2, vectorValue.Item1 * -1);// vector rotated 90° clockwise (TL -> BL)

        (int, int) bottomLeftPoint = (topLeftPoint.Item1 + rotatedVector.Item1, topLeftPoint.Item2 + rotatedVector.Item2);
        (int, int) bottomRightPoint = (topRightPoint.Item1 + rotatedVector.Item1, topRightPoint.Item2 + rotatedVector.Item2);

        //Check if all values are in bound of the forest
        if (bottomLeftPoint.Item1 < 0 //Smaller than row length
            || bottomLeftPoint.Item1 >= forest.Length //Bigger than row length
            || bottomLeftPoint.Item2 < 0 //Smaller than col length
            || bottomLeftPoint.Item2 >= forest[0].Length) //Bigger than col length
        {
            //Bottom left out of range
            return 0;
        }

        //Check if all values are in bound of the forest
        if (bottomRightPoint.Item1 < 0 //Smaller than row length
            || bottomRightPoint.Item1 >= forest.Length //Bigger than row length
            || bottomRightPoint.Item2 < 0 //Smaller than col length
            || bottomRightPoint.Item2 >= forest[0].Length) //Bigger than col length
        {
            //Bottom right out of range
            return 0;
        }

        if (forest[bottomLeftPoint.Item1][bottomLeftPoint.Item2] == '#'
            && forest[bottomRightPoint.Item1][bottomRightPoint.Item2] == '#')
        {
            return 1;
        }
        return 0;
    }
}
