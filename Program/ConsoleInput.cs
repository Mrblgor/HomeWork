using System;

namespace Program;

public class ConsoleInput : IUserInput
{
    public string? ReadLine() => Console.ReadLine();
}