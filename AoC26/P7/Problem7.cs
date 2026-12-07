using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace AoC26.P7;

public class Problem7
{
    private static readonly List<string> Datas = InputReader.ReadInput("P7/input.txt");
    private static Dictionary<string, string> Dico = [];
    private static Dictionary<string, HashSet<string>> DicoFull = [];

    public static void Solve1()
    {
        foreach (var item in Datas)
        {
            Dico.TryAdd(item.Split(" ")[0], item);
        }

        var (x, y) = FindCoordinate("SHOVEL");
        Console.WriteLine($"SHOVEL is located at ({x}, {y})");
    }

    public static void Solve2()
    {

        Dictionary<string, List<string>> dico1 = [];
        Dictionary<string, List<string>> dico2 = [];
        //This one can impersonate too
        foreach (var item in Datas)
        {
            if (item.Contains("between"))
            {
                //SHOVEL is between F and C can also be 
                //C is after F and SHOVEL
                //F is after C and SHOVEL
                var pieces = item.Split(" ");

                Populate($"{pieces[3]} is after {pieces[5]} and {pieces[0]}", dico1, dico2);
                Populate($"{pieces[5]} is after {pieces[3]} and {pieces[0]}", dico1, dico2);

            }

            if (item.Contains("from"))
            {
                //Create the "contrary" C is -91,+60 from D --> D is +91,-60 from C
                var contraryPieces = item.Split(" ");
                var translation = contraryPieces[2].Split(",");
                if (translation[0].Contains('+'))
                {
                    translation[0] = translation[0].Replace("+", "-");
                }
                else
                {
                    translation[0] = translation[0].Replace("-", "+");
                }
                if (translation[1].Contains('+'))
                {
                    translation[1] = translation[1].Replace("+", "-");
                }
                else
                {
                    translation[1] = translation[1].Replace("-", "+");
                }

                var contrary = $"{contraryPieces[4]} {contraryPieces[1]} {translation[0]},{translation[1]} {contraryPieces[3]} {contraryPieces[0]}";
                Populate(contrary, dico1, dico2);
            }
            Populate(item, dico1, dico2);
        }


        foreach (var firstStartLocation in dico1)
        {
            foreach (var val in firstStartLocation.Value)
            {
                foreach (var startLocations in dico2[val])
                {
                    foreach (var valueImpersonatedFromFirstStartLocation in dico1[startLocations])
                    {
                        if (DicoFull.TryGetValue(firstStartLocation.Key, out var setStart))
                        {
                            setStart.Add($"{firstStartLocation.Key}{valueImpersonatedFromFirstStartLocation}");
                        }
                        else
                        {
                            DicoFull.Add(firstStartLocation.Key, [$"{firstStartLocation.Key}{valueImpersonatedFromFirstStartLocation}"]);
                        }
                    }
                }
            }
        }
        HashSet<string> alreadyChecked = [];
        var (x, y) = FindCoordinateFromMultipath("X", alreadyChecked);
        Console.WriteLine($"X is located at ({x}, {y})");
    }

    private static (int x, int y) FindCoordinate(string locationName)
    {
        string location = Dico[locationName];
        var words = location.Split(" ");

        if (location.Contains("is between"))
        {
            var locationText1 = words[3];
            var locationText2 = words[5];

            var (x1, y1) = FindCoordinate(locationText1);
            var (x2, y2) = FindCoordinate(locationText2);

            return ((x1 + x2) / 2, (y1 + y2) / 2);
        }
        else if (location.Contains("from"))
        {
            var locationText1 = words[4];
            var translation = words[2].Split(",");

            var (x, y) = FindCoordinate(locationText1);

            return (x + int.Parse(translation[0].Trim('+')), y + int.Parse(translation[1].Trim('+')));
        }
        else
        {
            var coordinate = words[3].Split(",");
            return (int.Parse(coordinate[0]), int.Parse(coordinate[1]));
        }
    }

    private static (int x, int y) FindCoordinateFromMultipath(string locationName, HashSet<string> alreadyChecked)
    {
        if (DicoFull.TryGetValue(locationName, out var locations) && !alreadyChecked.TryGetValue(locationName, out _))
        {
            foreach (var location in locations)
            {
                var words = location.Split(" ");

                if (location.Contains("is between"))
                {
                    var locationText1 = words[3];
                    var locationText2 = words[5];
                    try
                    {
                        alreadyChecked.Add(locationName);
                        var (x1, y1) = FindCoordinateFromMultipath(locationText1, alreadyChecked);
                        var (x2, y2) = FindCoordinateFromMultipath(locationText2, alreadyChecked);

                        return ((x1 + x2) / 2, (y1 + y2) / 2);
                    }
                    catch (System.Exception)
                    {
                        continue;
                    }
                }
                else if (location.Contains("from"))
                {
                    var locationText1 = words[4];
                    var translation = words[2].Split(",");
                    try
                    {
                        alreadyChecked.Add(locationName);
                        var (x, y) = FindCoordinateFromMultipath(locationText1, alreadyChecked);

                        return (x + int.Parse(translation[0].Trim('+')), y + int.Parse(translation[1].Trim('+')));
                    }
                    catch (System.Exception)
                    {
                        continue;
                    }
                }
                else if (location.Contains("after"))
                {
                    
                    try
                    {
                       
                    }
                    catch (System.Exception)
                    {
                        continue;
                    }
                }
                else
                {
                    var coordinate = words[3].Split(",");
                    return (int.Parse(coordinate[0]), int.Parse(coordinate[1]));
                }
            }
        }

        throw new Exception("This path ends here without giving a possible answer, find another.");
    }

    private static void Populate(string item, Dictionary<string, List<string>> dico1, Dictionary<string, List<string>> dico2)
    {
        var locationStart = item.Split(" ")[0];

        var locationInfos = item[item.IndexOf(' ')..];

        if (dico1.TryGetValue(locationStart, out var listInfos))
        {
            listInfos.Add(locationInfos);
        }
        else
        {
            dico1.Add(locationStart, [locationInfos]);
        }

        if (dico2.TryGetValue(locationInfos, out var listStart))
        {
            listStart.Add(locationStart);
        }
        else
        {
            dico2.Add(locationInfos, [locationStart]);
        }
    }

}


