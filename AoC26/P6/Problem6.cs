using System;
using System.Data;
using System.Data.SqlTypes;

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
        Dictionary<string, (int x, int y)> grid = [];
        string[,] grid2 = new string[41, 41];

        /*
        The light with ID 1 goes at coordinates 47,30.
        The light with ID 2 goes at coordinates 29,59.
        The light with ID 3 goes at coordinates 56,35.
        
        it means that the distance from 1 to 2 is (18, -29)
        */


        int gridArea = map.Count;
        int gridLength = (int)Math.Sqrt(gridArea); //In that problem, the grid length on the side is 41 "element"

        var startingElement = map.First(x => x.Value.Count == 2); // Find one angle
        FillGridFrom2(startingElement, 0, 0, grid, grid2, map);


    }

    private static void FillGridFrom2(KeyValuePair<string, List<string>> startingElement, int offsetX, int offsetY, Dictionary<string, (int x, int y)> dicoGrid, string[,] grid, Dictionary<string, List<string>> fullMap)
    {
        if (dicoGrid.TryGetValue(startingElement.Key, out _))
        {
            return;
        }

        string[] fromValues = [startingElement.Value[0], startingElement.Value[1]];

        for (int i = 0; i < grid.GetLength(0); i++)
        {
            grid[i + offsetX, i + offsetY] = startingElement.Key;
            dicoGrid[startingElement.Key] = (i + offsetX, i + offsetY);

            var elementNotInGrid = startingElement.Value.First(x => !dicoGrid.TryGetValue(x, out _));
            var elementAroundAlreadyInGrid = startingElement.Value.Where(x => x != elementNotInGrid).ToList();

            //Find a matching from other values
            var elementNotInGridValues = fullMap.First(x => x.Key == elementNotInGrid);
            var elementAroundAlreadyInGridValues = elementAroundAlreadyInGrid.SelectMany(x => fullMap.First(y => y.Key == elementNotInGrid).Value).ToList();

            var next = elementNotInGridValues.Value.First(x => x != startingElement.Key && elementAroundAlreadyInGridValues.Contains(x));

            //Find the values where the 2 edges are joining --> moving in diagonal
            startingElement = fullMap.First(x => x.Key.Equals(next));

            //Next 2 values
            fromValues = [.. startingElement.Value.Where(x => !fromValues.Contains(x))];
        }

        fromValues = startingElement.Value.Where(x => !dicoGrid.TryGetValue(x, out _)).ToArray();

        if (offsetX == 0 && offsetY == 0)
        {
            FillGridFrom2(fullMap.First(x => x.Key == fromValues[0]), ++offsetX, offsetY, dicoGrid, grid, fullMap);
            FillGridFrom2(fullMap.First(x => x.Key == fromValues[1]), offsetX, ++offsetY, dicoGrid, grid, fullMap);
        }
        else if (offsetX > offsetY)
        {
            FillGridFrom2(fullMap.First(x => x.Key == fromValues[0]), ++offsetX, offsetY, dicoGrid, grid, fullMap);
        }
        else
        {
            FillGridFrom2(fullMap.First(x => x.Key == fromValues[0]), offsetX, ++offsetY, dicoGrid, grid, fullMap);
        }
    }

    private static void FillGridFrom(KeyValuePair<string, List<string>> startingElement, Dictionary<string, (int x, int y)> dicoGrid, string[,] grid, Dictionary<string, List<string>> fullMap)
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            var initialElement = startingElement;

            for (int j = 0; j < grid.GetLength(1); j++)
            {
                grid[i, j] = startingElement.Key;
                dicoGrid[startingElement.Key] = (i, j);

                var nextElementKey = startingElement.Value.Where(newKey => !dicoGrid.TryGetValue(newKey, out _) && fullMap[newKey].Count(val => !dicoGrid.TryGetValue(val, out _)) <= 2).ToList();

                if (j == 0 && i != 0)
                {
                    //first of the column, there is 2 possibilities, when we are not in the first line, this is very important to choose the correct one.
                    nextElementKey = nextElementKey.Where(x => fullMap[x].Count(val => dicoGrid.TryGetValue(val, out _)) >= 2).ToList();
                }

                startingElement = fullMap.First(x => x.Key == nextElementKey.First());

            }

            startingElement = fullMap.First(x => x.Key == initialElement.Value.First(x => !dicoGrid.TryGetValue(x, out _)));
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
