using System;

namespace Program;

class ConsoleInput : IUserInput
{
    public string? ReadLine() => Console.ReadLine();
}