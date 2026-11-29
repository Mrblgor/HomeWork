using System;

namespace Program;

internal class ConsoleInput : IUserInput
{
    public string? ReadLine() => Console.ReadLine();
}