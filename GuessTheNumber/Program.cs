using System;

namespace GuessTheNumber
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в игру 'Угадай число'!");
            Console.WriteLine("Я загадал число от 1 до 100. Попробуй угадать!");

            var game = new GuessingGame(1, 100);
            bool isGuessed = false;

            while (!isGuessed)
            {
                Console.Write("Введите ваше предположение: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int guess))
                {
                    var result = game.MakeGuess(guess);

                    switch (result)
                    {
                        case GuessResult.TooLow:
                            Console.WriteLine("Слишком мало! Попробуйте ещё раз.");
                            break;
                        case GuessResult.TooHigh:
                            Console.WriteLine("Слишком много! Попробуйте ещё раз.");
                            break;
                        case GuessResult.Correct:
                            Console.WriteLine($"Поздравляю! Вы угадали число {game.SecretNumber} за {game.Attempts} попыток.");
                            isGuessed = true;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Пожалуйста, введите корректное число.");
                }
            }
        }
    }

    public class GuessingGame
    {
        private readonly int _min;
        private readonly int _max;
        private readonly Random _random;

        public int SecretNumber { get; set; }
        public int Attempts { get; private set; }

        public GuessingGame(int min, int max)
        {
            _min = min;
            _max = max;
            _random = new Random();
            SecretNumber = _random.Next(_min, _max + 1);
            Attempts = 0;
        }

        public GuessResult MakeGuess(int guess)
        {
            Attempts++;

            if (guess < SecretNumber)
                return GuessResult.TooLow;
            if (guess > SecretNumber)
                return GuessResult.TooHigh;

            return GuessResult.Correct;
        }
    }

    public enum GuessResult
    {
        TooLow,
        TooHigh,
        Correct
    }
}