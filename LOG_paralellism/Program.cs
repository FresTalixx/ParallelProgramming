//using static System.Net.WebRequestMethods;

//Завдання: Паралельна обробка файлів логів за допомогою TPL та PLINQ

//Створити консольний застосунок для аналізу великої кількості лог-файлів.

//Умови

//У папці знаходиться багато текстових файлів логів.

//Кожен файл містить рядки виду:

//INFO: User login
//ERROR: Database connection failed
//WARNING: Low memory
//INFO: File uploaded
//ERROR: Access denied
//Необхідно реалізувати
//1. Генерація тестових файлів

//Програма повинна:

using LOG_paralellism;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

var jsonString = File.ReadAllText("FolderPath.json");

var config = JsonSerializer.Deserialize<Config>(jsonString);

if (config == null) { return; }

var filePath = config.filePath + "logs\\";

Directory.CreateDirectory(filePath);

var random = new Random();

string getRandomLogMessage()
{
    var randomNum = random.Next(1, 6);

    if (randomNum == 1)
    {
        return "INFO: User login";

    }
    else if (randomNum == 2)
    {
        return "ERROR: Database connection failed";
    }
    else if (randomNum == 3)
    {
        return "WARNING: Low memory";
    }
    else if (randomNum == 4)
    {
        return "INFO: File uploaded";
    }
    else
    {
        return "ERROR: Access denied";
    }
}

for (int i = 0; i < 50; i++)
{
    var currentLogFilePath = filePath + $"log{i + 1}.txt";
    using var fileLog = File.Open(currentLogFilePath, FileMode.OpenOrCreate);
    for (int j = 0; j < 10_000;  j++)
    {
        fileLog.Write(Encoding.UTF8.GetBytes(getRandomLogMessage() + Environment.NewLine));
    }
    fileLog.Close();

}

var sw = Stopwatch.StartNew();

var infoCount = 0;
var warningCount = 0;
var errorCount = 0;

Parallel.ForEach(Directory.GetFiles(filePath), (file) =>
{
    using var fileLog = File.Open(file, FileMode.Open);
    using var reader = new StreamReader(fileLog);
    while (!reader.EndOfStream)
    {
        var line = reader.ReadLine();
        if (line != null)
        {
            if (line.StartsWith("INFO"))
            {
                Interlocked.Increment(ref infoCount);
            }
            else if (line.StartsWith("WARNING"))
            {
                Interlocked.Increment(ref warningCount);
            }
            else if (line.StartsWith("ERROR"))
            {
                Interlocked.Increment(ref errorCount);
            }
        }
    }
});

Console.WriteLine($"INFO: {infoCount}, WARNING: {warningCount}, ERROR: {errorCount}");


var errorLines = Directory.GetFiles(filePath)
    .AsParallel()
    .AsOrdered()
    .SelectMany(file => File.ReadLines(file))
    .Where(line => line.StartsWith("ERROR"))
    .Distinct()
    .ToList();

Console.WriteLine("Unique ERROR lines (100):");
foreach (var line in errorLines.Take(100))
{
    Console.WriteLine(line);
}


sw.Stop();
Console.WriteLine("Time taken: " + sw.ElapsedMilliseconds + " ms");



//створити папку logs;
//згенерувати не менше 50 файлів;
//у кожному файлі записати випадкові повідомлення;
//кількість рядків у файлі — не менше 10000.
//2. Паралельна обробка файлів

//Використовуючи Parallel.ForEach або Task, необхідно:

//паралельно прочитати всі файли;
//порахувати:
//кількість INFO;
//кількість WARNING;
//кількість ERROR;
//знайти файл з найбільшою кількістю помилок.
//3. Використання PLINQ

//За допомогою PLINQ:

//знайти всі рядки з ERROR;
//відсортувати їх;
//залишити лише унікальні;
//зберегти результат у список.

//Обов’язково використати:

//AsParallel();
//AsOrdered();
//WithDegreeOfParallelism().
//4.Вимірювання продуктивності

//Через Stopwatch:

//виміряти час звичайної обробки;
//виміряти час паралельної обробки;
//порівняти результати.
//5.Синхронізація

//Оскільки декілька потоків будуть змінювати спільні змінні:

//правильно організувати синхронізацію;
//використати:
//lock
//або
//Interlocked.
