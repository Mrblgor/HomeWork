namespace Program;

internal class Test : IGameRules
{
    public bool Control(int numbUser, int start, int end)
    {
        return numbUser >= start && numbUser <= end;
    }

    public Exodus Skelet(int numbUser, int secrteNumbers)
    {
        if (numbUser > secrteNumbers) return Exodus.Less;
        if (numbUser < secrteNumbers) return Exodus.More;
        return Exodus.Victory;
    }
}