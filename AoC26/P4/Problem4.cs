namespace AoC26.P4;


public class Problem4
{

    private static readonly List<string> Datas = InputReader.ReadInput("P4/input.txt");

    public static void Solve1()
    {
        int count = 0;

        foreach (var item in Datas)
        {
            //Trime to reduce unecessary datas.
            var trimmedItem = item.Trim('?');
            if (trimmedItem.Length == 0)
            {
                //Only for full "?"
                count++;
            }
            else
            {
                count += FindSmallestPatternInString(trimmedItem);
            }
        }
        Console.WriteLine(count);
    }

    public static void Solve2()
    {
        string fullBarcode = string.Join("", Datas);
        Console.WriteLine(FindSmallestPatternInString(fullBarcode));
    }

    private static int FindSmallestPatternInString(string text)
    {
        int result = 0;
        for (int i = 1; i <= text.Length; i++)
        {
            char[] candidates = new char[i];
            bool patternSizeIsPossible = true;
            for (int j = 0; j < text.Length; j++)
            {
                if (text[j] == '?') 
                {
                    //Unknown, dont treat this
                    continue;
                } 
                else if (candidates[j % i] == '\0' || candidates[j % i] == text[j]) 
                {
                    //The candidate is not sets OR the candidate already is the exact same char we are testing -> fills the pattern
                    candidates[j % i] = text[j];
                }
                else
                {
                    //There is a collision
                    patternSizeIsPossible = false;
                    break;
                }
            }
            if (patternSizeIsPossible)
            {
                result = i;
                break;
            }
        }
        return result;
    }

}
