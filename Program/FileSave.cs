using System;
using System.IO;

namespace Program;

internal class FileSave(string filePath) : IFileSave
{
    private readonly string _filePath = filePath;

    public void Save(string messag)
    {
        File.AppendAllText(_filePath, $"[{DateTime.Now}]: {messag}\n");
    }
}