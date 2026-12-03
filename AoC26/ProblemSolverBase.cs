using System;

namespace AoC26;

public abstract class ProblemSolverBase
{
    private readonly string inputPath;
    public ProblemSolverBase(string inputPath)
    {
        this.inputPath = inputPath;
    }

    public abstract void InputTreament(string input);
    public abstract void FinalTreatment();
    public abstract void DisplayAnswers();

    public void TreatPerLine()
    {
        try
        {
            // Open the text file using a stream reader.
            using StreamReader reader = new(this.inputPath);
            string? line;
            while ((line = reader.ReadLine()) != null)
                // Read the stream as a string.
                InputTreament(line);
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
        }
        FinalTreatment();
        DisplayAnswers();
    }

    public void TreatPerChar()
    {
        try
        {
            // Open the text file using a stream reader.
            using StreamReader reader = new(inputPath);
            char? character;
            while ((character = (char)reader.Read()) != null)
                // Read the stream as a string.
                InputTreament(character.ToString()!);
        }
        catch (IOException e)
        {
            Console.WriteLine("The file could not be read:");
            Console.WriteLine(e.Message);
        }

        FinalTreatment();
        DisplayAnswers();
    }
}
