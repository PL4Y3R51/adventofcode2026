using AoC26;
using AoC26.P1;
using AoC26.P11;
using AoC26.P2;
using AoC26.P3;
using AoC26.P4;
using AoC26.P5;
using AoC26.P6;
using AoC26.P7;
using AoC26.P8;
using AoC26.P9;

ColoredConsoleWriter.WriteColored("A", ConsoleColor.Green);
ColoredConsoleWriter.WriteColored("o", ConsoleColor.White);
ColoredConsoleWriter.WriteColored("C", ConsoleColor.Red);
ColoredConsoleWriter.WriteColored(" ", ConsoleColor.White);
ColoredConsoleWriter.WriteColored("2", ConsoleColor.Green);
ColoredConsoleWriter.WriteColored("6", ConsoleColor.Red);
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("J1 ----------");
Problem1.Solve1();
Console.WriteLine();
Problem1.Solve2();
Console.WriteLine();

Console.WriteLine("J2 ----------");
Problem2.Solve1();
Console.WriteLine();
Problem2.Solve2();
Console.WriteLine();

Console.WriteLine("J3 ----------");
Problem3.Solve1();
Console.WriteLine();
Problem3.Solve2();
Console.WriteLine();
//await Problem3Animate.Solve1();


Console.WriteLine("J4 ----------");
Problem4.Solve1();
Console.WriteLine();
Problem4.Solve2();
Console.WriteLine();

Console.WriteLine("J5 ----------");
Problem5.Solve1();
Console.WriteLine();
Problem5.Solve2();
Console.WriteLine();
Problem5.Solve2WithRegexOperationMatching();
Console.WriteLine();

Console.WriteLine("J6 ----------");
Problem6.Solve1();
Console.WriteLine();
Problem6.Solve2();
Console.WriteLine();

Console.WriteLine("J7 ----------");
Problem7.Solve1();
Console.WriteLine();
//Problem7.Solve2();
Console.WriteLine();

Console.WriteLine("J8 ----------");
Problem8.Solve1();
Console.WriteLine();
Problem8.Solve2();
Console.WriteLine();

Console.WriteLine("J9 ----------");
Problem9.Solve1();
Console.WriteLine();
//Problem9.Solve2();
Console.WriteLine();

Console.WriteLine("J11 ----------");
Problem11.Solve1();
Console.WriteLine();
Problem11.Solve2();
Console.WriteLine();