using System;

namespace Program;

internal class GameSession(
    INumberGenerator generator,
    IGameRules rules,
    IUserInput input,
    int lives)
{
    public delegate void GameMessage(string message);
    public event GameMessage? OnGameMessage;
    public event Action<string>? OnGameSave;

    private readonly INumberGenerator _generator = generator;
    private readonly IGameRules _rules = rules;
    private readonly IUserInput _input = input;
    private int _lives = lives;

    public void Start(int left, int right)
    {
        int secret = _generator.GetNumber(left, right);
        OnGameMessage?.Invoke($"Числовые границы игры [ {left} : {right} ]");
        OnGameMessage?.Invoke($"У вас есть {_lives} жизней");

        while (_lives > 0)
        {
            OnGameMessage?.Invoke("Введи число");
            bool numbUserTroo = int.TryParse(_input.ReadLine(), out int numbUser);

            if (numbUserTroo == false)
            {
                OnGameMessage?.Invoke("Вы вводите не число");
                _lives--;
                OnGameMessage?.Invoke($"Жизней осталось {_lives}");
                continue;
            }

            bool proverka = _rules.Control(numbUser, left, right);
            if (proverka == false)
            {
                OnGameMessage?.Invoke("Число выходит за границы игры");
                _lives--;
                OnGameMessage?.Invoke($"Жизней осталось {_lives}");
                continue;
            }

            Exodus result = _rules.Skelet(numbUser, secret);
            if (result == Exodus.Victory)
            {
                OnGameMessage?.Invoke("Ура!!! Победа!!!");
                OnGameSave?.Invoke($" Победа! Осталось жизней: {_lives}\n");
                return;
            }

            if (result == Exodus.More)
            {
                OnGameMessage?.Invoke("Загаданное число больше");
            }

            if (result == Exodus.Less)
            {
                OnGameMessage?.Invoke("Загаданное число меньше");
            }

            _lives--;
            OnGameMessage?.Invoke($"Жизней осталось {_lives}");
        }

        OnGameSave?.Invoke($" Поражение! Жизни закончились. {_lives}\n");
        OnGameMessage?.Invoke("Вы проиграли жизни закончились");
    }
}