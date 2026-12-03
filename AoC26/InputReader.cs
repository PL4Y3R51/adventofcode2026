using System;

namespace ADC26;

public static class InputReader
{
    public static List<string> ReadInput(string textfile)
    {
        List<string> result = [];
        try
        {
            // Open the text file using a stream reader.
            using StreamReader reader = new(textfile);
            string? line;
            while ((line = reader.ReadLine()) != null)
                // Read the stream as a string.
                result.Add(line);
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
        }
        return result;
    }

    public static List<char> ReadInputPerCharacter(string textfile)
    {
        List<string> result = [];
        try
        {
            // Open the text file using a stream reader.
            using StreamReader reader = new(textfile);
            string? line;
            while ((line = reader.ReadLine()) != null)
                // Read the stream as a string.
                result.Add(line);
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
        }

        return result[0].ToCharArray().ToList();
    }

    
}
