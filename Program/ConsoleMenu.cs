namespace Program;

internal class ConsoleMenu(IEnumerable<DifficultyLevel> difficulties, IUserInput input)
{
    private readonly IEnumerable<DifficultyLevel> _difficulties = difficulties;
    private readonly IUserInput _input = input;

    public DifficultyLevel? SelectDifficulty()
    {
        Console.WriteLine("Выбери сложность игры");
        foreach (var level in _difficulties)
        {
            Console.WriteLine($"{level.Id} - {level.Name}: {level.Lives} жизней");
        }

        if (!int.TryParse(_input.ReadLine(), out int complexity))
        {
            Console.WriteLine("Ошибка: нужно ввести число!");
            return null;
        }

        var selected = _difficulties.FirstOrDefault(d => d.Id == complexity);
        if (selected is null)
        {
            Console.WriteLine("Дальше Бога нет");
        }

        return selected;
    }

    public void Viborka(GameSession session)
    {
        Console.WriteLine($"Хотите сами выставить границы или же поиграть со встроиными границами?");
        Console.WriteLine("1 - Сам");
        Console.WriteLine("2 - Встроенные");

        if (!int.TryParse(_input.ReadLine(), out int lox))
        {
            Console.WriteLine("Такой команды нет!!!");
            return;
        }

        switch (lox)
        {
            case 1:
                Console.WriteLine("Введи граници");
                bool userLeft = int.TryParse(_input.ReadLine(), out int start);
                bool userRight = int.TryParse(_input.ReadLine(), out int end);
                if (userLeft && userRight && start < end)
                {
                    session.Start(start, end);
                }
                else
                {
                    Console.WriteLine("Границы игры должны бить числами и левая граница должна быть меньше правой");
                }
                break;

            case 2:
                Console.WriteLine("Запуск со встроенными границами");
                session.Start(1, 100);
                break;

            default:
                Console.WriteLine("Такой команды нет!!!");
                break;
        }
    }
}