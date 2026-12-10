using System.Collections.Generic;


int count = ReadIntInRange("Сколько результатов сохранить (0–10): ", 0, 10);
List<int> scores = new List<int>();
int errors = 0;

while (scores.Count < count)
{
    try
    {
        Console.Write($"Результат {scores.Count + 1}: ");
        int score = int.Parse(Console.ReadLine() ?? "");
        AddScore(scores, score);
        Console.WriteLine("Результат сохранён");
    }
    catch (FormatException)
    {
        errors++;
        Console.WriteLine("Ошибка: введите целое число");
    }
    catch (OverflowException)
    {
        errors++;
        Console.WriteLine("Ошибка: число вне диапазона int");
    }
    catch (ArgumentOutOfRangeException)
    {
        errors++;
        Console.WriteLine("Ошибка: результат должен быть от 0 до 100");
    }
    finally
    {
        Console.WriteLine("Попытка ввода завершена");
    }
}

int sum = SumScores(scores);

Console.WriteLine();
Console.WriteLine(">>> Итоги ввода <<<");
Console.WriteLine();
Console.WriteLine($"Сохранено результатов: {scores.Count}");
Console.WriteLine($"Ошибок ввода результатов: {errors}");
Console.WriteLine("Результаты:");

if (scores.Count == 0)
{
    Console.WriteLine("Список пуст");
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine("Среднее не вычисляется: список пуст");
}
else
{
    for (int i = 0; i < scores.Count; i++)
    {
        Console.WriteLine($"{i}: {scores[i]}");
    }
    Console.WriteLine($"Сумма: {sum}");
    double average = (double)sum / scores.Count;
    Console.WriteLine($"Среднее: {average}");
}


int ReadIntInRange(string prompt, int min, int max)
{
    if (min > max)
    {
        throw new ArgumentException("Минимум не может быть больше максимума");
    }

    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}

void AddScore(List<int> scores, int score)
{
    if (score < 0 || score > 100)
    {
        throw new ArgumentOutOfRangeException(
            nameof(score), "Результат должен быть от 0 до 100");
    }

    scores.Add(score);
}

int SumScores(List<int> scores)
{
    int sum = 0;
    for (int i = 0; i < scores.Count; i++)
    {
        sum += scores[i];
    }
    return sum;
}
