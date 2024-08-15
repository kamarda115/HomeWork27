using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "dictionary.txt");

        var words = File.ReadAllLines(filePath).ToList();

        Random random = new Random();
        string selectedWord = words[random.Next(words.Count)];

        char[] hiddenWord = new string('*', selectedWord.Length).ToCharArray();

        int attempts = 0;
        int maxAttempts = 10;

        while (true)
        {
            Console.WriteLine("Слово: " + new string(hiddenWord));
            Console.Write("Введите букву или слово: ");
            string input = Console.ReadLine();

            if (input.Length == 1)
            {
                char guessedLetter = input[0];
                bool isLetterFound = false;

                for (int i = 0; i < selectedWord.Length; i++)
                {
                    if (selectedWord[i] == guessedLetter)
                    {
                        hiddenWord[i] = guessedLetter;
                        isLetterFound = true;
                    }
                }

                if (!isLetterFound)
                {
                    attempts++;
                    Console.WriteLine("Нет такой буквы. Попыток осталось: " + (maxAttempts - attempts));
                }
            }
            else if (input.Length == selectedWord.Length && input == selectedWord)
            {
                Console.WriteLine("Вы выиграли! Слово было: " + selectedWord);
                Console.WriteLine("Вы угадали слово за " + attempts + " попыток.");
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Неверное слово. Попыток осталось: " + (maxAttempts - attempts));
            }

            if (new string(hiddenWord) == selectedWord)
            {
                Console.WriteLine("Вы выиграли! Слово было: " + selectedWord);
                Console.WriteLine("Вы угадали слово за " + attempts + " попыток.");
                break;
            }

            if (attempts >= maxAttempts)
            {
                Console.WriteLine("Игра окончена! Слово было: " + selectedWord);
                break;
            }
        }
    }
}
