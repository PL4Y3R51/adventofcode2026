using System;
using System.Data;
using System.Data.SqlTypes;
using Microsoft.VisualBasic;

namespace AoC26.P6;

public static class Problem6
{
    private static readonly List<string> Datas = InputReader.ReadInput("P6/input.txt");

    public static void Solve1()
    {

        Dictionary<string, List<string>> map = UnifiyEntries();

        int gridArea = map.Count;
        int gridLength = (int)Math.Sqrt(gridArea); //In that problem, the grid length on the side is 41 "element"
        int itemToFindIndex = gridLength / 2; // that means, if i put it in a grid, i need to find in column #20

        var startingElement = map.First(x => x.Value.Count == 2); // Find one angle
        string[] fromValues = [startingElement.Value[0], startingElement.Value[1]];
        for (int i = 0; i < itemToFindIndex; i++)
        {

            var elementValuesSide1 = map[fromValues[0]];
            var elementValuesSide2 = map[fromValues[1]];

            //Find the values where the 2 edges are joining --> moving in diagonal
            var nextPoint = elementValuesSide1.First(x => x != startingElement.Key && elementValuesSide2.Contains(x));
            startingElement = map.First(x => x.Key.Equals(nextPoint));

            //next 2 values
            fromValues = [.. startingElement.Value.Where(x => !fromValues.Contains(x))];
        }

        Console.WriteLine(startingElement.Key + " linked to " + string.Join(',', startingElement.Value));
    }


    public static void Solve2()
    {
        Dictionary<string, List<string>> map = UnifiyEntries();
        int gridArea = map.Count;
        int gridLength = (int)Math.Sqrt(gridArea);
        Dictionary<string, (int x, int y)> grid = [];

        /*
        The light with ID 1 goes at coordinates 47,30.
        The light with ID 2 goes at coordinates 29,59.
        The light with ID 3 goes at coordinates 56,35.
        */


        var startingElement = map.First(x => x.Value.Count == 2); // Find one angle

        FillGridFrom(startingElement, grid, map);

        var (from1To2X, from1To2Y) = (47 - 29, 30 - 59); //Represent the vector from 1 to 2
        var (from1To3X, from1To3Y) = (47 - 56, 30 - 35); //Represent the vector from 1 to 3

        bool orientationFound = false;

        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < 4; i++)
            {
                var coordinateOf1 = grid["1"];
                var coordinateOf2 = grid["2"];
                var coordinateOf3 = grid["3"];

                if (coordinateOf1.x - coordinateOf2.x == from1To2X
                    && coordinateOf1.y - coordinateOf2.y == from1To2Y
                    && coordinateOf1.x - coordinateOf3.x == from1To3X
                    && coordinateOf1.y - coordinateOf3.y == from1To3Y
                    )
                {
                    //Oriented correctly !   
                    orientationFound = true;
                    break;
                }

                //Rotate 90°
                grid = Rotate90Clockwise(grid);
            }
            if (!orientationFound)
            {
                //Flip
                grid = Flip(grid);
            }
            else
            {
                break;
            }
        }

        //Calculate offset from real grid to not actual system
        var (coordinateOf1X, coordinateOf1Y) = grid["1"];
        var (offsetX, offsetY) = (47 - coordinateOf1X, 30 - coordinateOf1Y);


        Console.WriteLine("Coordinate of ID: 2026 -> " + (grid["2026"].x + offsetX) + "," + (grid["2026"].y + offsetY));

    }

    private static Dictionary<string, (int x, int y)> Rotate90Clockwise(Dictionary<string, (int x, int y)> grid)
    {
        int gridArea = grid.Count;
        int gridLength = (int)Math.Sqrt(gridArea);

        Dictionary<string, (int x, int y)> rotatedGrid = [];

        foreach (var coordinate in grid)
        {
            var newCoordinateX = coordinate.Value.y;
            var newCoordinateY = (gridLength - 1) - coordinate.Value.x;
            rotatedGrid.Add(coordinate.Key, (newCoordinateX, newCoordinateY));
        }

        return rotatedGrid;
    }

    private static Dictionary<string, (int x, int y)> Flip(Dictionary<string, (int x, int y)> grid)
    {
        int gridArea = grid.Count;
        int gridLength = (int)Math.Sqrt(gridArea);

        Dictionary<string, (int x, int y)> flippedGrid = [];

        foreach (var coordinate in grid)
        {
            var newCoordinateX = coordinate.Value.x;
            var newCoordinateY = (gridLength - 1) - coordinate.Value.y;
            flippedGrid.Add(coordinate.Key, (newCoordinateX, newCoordinateY));
        }

        return flippedGrid;
    }


    private static void FillGridFrom(KeyValuePair<string, List<string>> startingElement, Dictionary<string, (int x, int y)> dicoGrid, Dictionary<string, List<string>> fullMap)
    {
        int gridArea = fullMap.Count;
        int gridLength = (int)Math.Sqrt(gridArea);

        for (int i = 0; i < gridLength; i++)
        {
            var initialElement = startingElement;

            for (int j = 0; j < gridLength; j++)
            {
                dicoGrid[startingElement.Key] = (i, j);

                var nextElementKey = startingElement.Value.Where(newKey => !dicoGrid.TryGetValue(newKey, out _) && fullMap[newKey].Count(val => !dicoGrid.TryGetValue(val, out _)) <= 2).ToList();
                if (i != 0)
                {
                    if (j == 0)
                    {
                        //first of the column, there is 2 possibilities, when we are not in the first line, this is very important to choose the correct one.
                        nextElementKey = nextElementKey.Where(x => fullMap[x].Count(val => dicoGrid.TryGetValue(val, out _)) >= 2).ToList();
                    }
                    else if (j != 0)
                    {
                        nextElementKey = nextElementKey.Where(newKey => fullMap[newKey].Count(val => dicoGrid.TryGetValue(val, out _)) == 2).ToList();
                    }
                }
                if (j != gridLength - 1)
                {
                    startingElement = fullMap.First(x => x.Key == nextElementKey.First());
                }

            }
            if (i != gridLength - 1)
            {
                startingElement = fullMap.First(x => x.Key == initialElement.Value.First(x => !dicoGrid.TryGetValue(x, out _)));
            }

        }
    }

    private static Dictionary<string, List<string>> UnifiyEntries()
    {
        Dictionary<string, List<string>> map = [];

        foreach (var item in Datas)
        {
            var keyValues = item.Split('-');

            var key = keyValues[0];
            var values = keyValues[1].Split(',');

            if (map.TryGetValue(key, out List<string>? value))
            {
                value.AddRange(values);
            }
            else
            {
                map.Add(key, values.ToList());
            }

            foreach (var val in values)
            {
                if (map.TryGetValue(val, out List<string>? valueValue))
                {
                    valueValue.Add(key);
                }
                else
                {
                    map.Add(val, [key]);
                }
            }
        }
        return map;
    }

}
