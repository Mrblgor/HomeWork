namespace Program;

public class ConsoleMenu(IEnumerable<DifficultyLevel> difficulties, IUserInput input)
{
    public event Action<string>? OnMenuMessage;

    private readonly IEnumerable<DifficultyLevel> _difficulties = difficulties;
    private readonly IUserInput _input = input;

    public DifficultyLevel? SelectDifficulty()
    {
        OnMenuMessage?.Invoke("Выбери сложность игры");
        foreach (var level in _difficulties)
        {
            OnMenuMessage?.Invoke($"{level.Id} - {level.Name}: {level.Lives} жизней");
        }

        if (!int.TryParse(_input.ReadLine(), out int complexity))
        {
            OnMenuMessage?.Invoke("Ошибка: нужно ввести число!");
            return null;
        }

        var selected = _difficulties.FirstOrDefault(d => d.Id == complexity);
        if (selected is null)
        {
            OnMenuMessage?.Invoke("Дальше Бога нет");
        }

        return selected;
    }

    public void Viborka(GameSession session)
    {
        OnMenuMessage?.Invoke("Хотите сами выставить границы или же поиграть со встроиными границами?");
        OnMenuMessage?.Invoke("1 - Сам");
        OnMenuMessage?.Invoke("2 - Встроенные");

        if (!int.TryParse(_input.ReadLine(), out int lox))
        {
            OnMenuMessage?.Invoke("Такой команды нет!!!");
            return;
        }

        switch (lox)
        {
            case 1:
                OnMenuMessage?.Invoke("Введи граници");
                bool userLeft = int.TryParse(_input.ReadLine(), out int start);
                bool userRight = int.TryParse(_input.ReadLine(), out int end);
                if (userLeft && userRight && start < end)
                {
                    session.Start(start, end);
                }
                else
                {
                    OnMenuMessage?.Invoke("Границы игры должны бить числами и левая граница должна быть меньше правой");
                }
                break;

            case 2:
                OnMenuMessage?.Invoke("Запуск со встроенными границами");
                session.Start(1, 100);
                break;

            default:
                OnMenuMessage?.Invoke("Такой команды нет!!!");
                break;
        }
    }
}