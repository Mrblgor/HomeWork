namespace Program;

public interface INumberGenerator
{
    int GetNumber(int start, int end);
}

public interface IGameRules
{
    bool Control(int numbUser, int start, int end);
    Exodus Skelet(int numbUser, int secrteNumbers);
}

public interface IUserInput
{
    string? ReadLine();
}

public interface IFileSave
{
    void Save(string messag);
}