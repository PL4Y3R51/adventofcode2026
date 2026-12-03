using System;
using System.Numerics;

namespace ADC26.P3;

public class Problem3
{
    private static readonly List<string> Datas = InputReader.ReadInput("P3/input.txt");

    public static void Solve1()
    {
        char[][] formattedDatas = FormatInput(Datas);

        int count = 0;

        for (int i = 0; i < formattedDatas.Length; i++)
        {
            for (int j = 0; j < formattedDatas[i].Length; j++)
            {
                var currentItem = formattedDatas[i][j];
                if (currentItem == '#')
                {
                    for (int k = j + 1; k < formattedDatas[i].Length; k++)
                    {
                        if (formattedDatas[i][k] == '#')
                        {
                            //Potential square detected
                            count += FindIfSquare(formattedDatas, i, j, k);
                        }
                    }
                }
            }
        }

        Console.WriteLine(count);

    }


    public static void Solve2()
    {
        //Re arrange collection
        char[][] formattedDatas = FormatInput(Datas);

        int count = 0;

        for (int i = 0; i < formattedDatas.Length; i++)
        {
            for (int j = 0; j < formattedDatas[i].Length; j++)
            {
                var currentItem = formattedDatas[i][j];
                if (currentItem == '#')
                {
                    for (int i2 = i; i2 < formattedDatas.Length; i2++)
                    {
                        for (int j2 = j + 1; j2 < formattedDatas[i2].Length; j2++)
                        {
                            if (formattedDatas[i2][j2] == '#')
                            {
                                count += FindIfSquareByVectorisation(formattedDatas, (i, j), (i2, j2));
                            }
                        }
                    }
                }
            }
        }
        Console.WriteLine(count);
    }

    private static int FindIfSquare(char[][] forest, int rowIndex, int colIndexLeft, int colIndexRight)
    {
        int squareSideLength = colIndexRight - colIndexLeft;
        int bottomRowIndex = rowIndex + squareSideLength;

        if (bottomRowIndex >= forest.Length) return 0;

        if (forest[bottomRowIndex][colIndexLeft] == '#'
            && forest[bottomRowIndex][colIndexRight] == '#')
        {
            return 1;
        }
        return 0;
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

    private static int FindIfSquareByVectorisation(char[][] forest, (int, int) topLeftPoint, (int, int) topRightPoint)
    {
        (int, int) vectorValue = (topRightPoint.Item1 - topLeftPoint.Item1, topRightPoint.Item2 - topLeftPoint.Item2); //vector between 2 top points (TL -> TR)
        (int, int) rotatedVector = (vectorValue.Item2, vectorValue.Item1 * -1);// vector rotated 90° clockwise (TL -> BL)

        (int, int) bottomLeftPoint = (topLeftPoint.Item1 + rotatedVector.Item1, topLeftPoint.Item2 + rotatedVector.Item2);
        (int, int) bottomRightPoint = (topRightPoint.Item1 + rotatedVector.Item1, topRightPoint.Item2 + rotatedVector.Item2);

        //Check if all values are in bound of the FOREST
        if (bottomLeftPoint.Item1 < 0 //Smaller than row length
            || bottomLeftPoint.Item1 >= forest.Length //Bigger than row length
            || bottomLeftPoint.Item2 < 0 //Smaller than col length
            || bottomLeftPoint.Item2 >= forest[0].Length) //Bigger than col length
        {
            //Bottom left out of range
            return 0;
        }

        //Check if all values are in bound of the FOREST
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
