namespace HomeWork27;

internal abstract class Program
{
    private static void Main()
    {
        var projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
        var dictionaryPath = Path.Combine(projectDirectory, "dictionary.txt");
        var usedWordsPath = Path.Combine(projectDirectory, "used_words.txt");

        var words = File.ReadAllLines(dictionaryPath).ToList();
        var usedWords = new HashSet<string>();

        if (File.Exists(usedWordsPath))
        {
            usedWords = File.ReadAllLines(usedWordsPath).ToHashSet();
        }

        words = words.Where(word => !usedWords.Contains(word)).ToList();

        if (words.Count == 0)
        {
            Console.WriteLine("Все слова уже использованы.");
            return;
        }

        Random random = new Random();
        string selectedWord = words[random.Next(words.Count)];

        char[] hiddenWord = new string('*', selectedWord.Length).ToCharArray();

        int attempts = 0;
        int maxAttempts = 6;

        while (true)
        {
            Console.WriteLine("Слово: " + new string(hiddenWord));
            Console.WriteLine($"Попытки: {attempts}/{maxAttempts}");
            Console.Write("Введите букву или слово целиком: ");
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
                    Console.WriteLine("Нет такой буквы!");
                }

                if (new string(hiddenWord) == selectedWord)
                {
                    Console.WriteLine($"Вы выиграли! Слово было: \"{selectedWord}\". Вы угадали его за {attempts} попыток.");
                    break;
                }
            }
            else if (input == selectedWord)
            {
                Console.WriteLine($"Вы выиграли! Слово было: \"{selectedWord}\". Вы угадали его за {attempts + 1} попыток.");
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Неверное слово.");
            }

            if (attempts >= maxAttempts)
            {
                Console.WriteLine($"Вы проиграли! Слово было: \"{selectedWord}\".");
                break;
            }
        }

        File.AppendAllLines(usedWordsPath, new[] { selectedWord });
    }
}