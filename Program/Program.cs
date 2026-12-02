namespace Program;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        INumberGenerator myGem = new RandomNumber();
        IGameRules rules = new Test();
        IUserInput input = new ConsoleInput();

        var difficulties = new List<DifficultyLevel>
        {
            new(1, "Легкая сложность", 10),
            new(2, "Средняя сложность", 5),
            new(3, "Хард сложность", 2)
        };

        Console.WriteLine("--------------------------------------------");
        Console.WriteLine("Привет, это Игра \"Угадай Число\" ");

        var menu = new ConsoleMenu(difficulties, input);
        menu.OnMenuMessage += Console.WriteLine;
        DifficultyLevel? selectedDifficulty = menu.SelectDifficulty();
        if (selectedDifficulty is null)
            return;

        int lives = selectedDifficulty.Lives;
        GameSession session = new(myGem, rules, input, lives);
        IFileSave saver = new FileSave("GameStats.txt");

        session.OnGameMessage += Console.WriteLine;
        session.OnGameSave += saver.Save;

        menu.Viborka(session);

        Console.WriteLine("Нажмите любую клавишу для выхода из игры");
        Console.ReadKey();
        Console.Clear();
    }
}
