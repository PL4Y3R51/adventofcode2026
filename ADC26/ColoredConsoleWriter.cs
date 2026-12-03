using System;

namespace ADC26;

public static class ColoredConsoleWriter
{
    public static void WriteColored(string message, ConsoleColor fg)
    {
        Console.ForegroundColor = fg;
        Console.Write(message);
        Console.ResetColor();
    }
}
