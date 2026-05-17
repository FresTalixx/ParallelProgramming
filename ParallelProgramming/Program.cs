//Завдання: Аналіз великого масиву чисел за допомогою PLINQ

//Створити консольний застосунок для аналізу великого масиву випадкових чисел із використанням PLINQ.

//Умови
//Згенерувати список із 10 000 000 випадкових чисел.
//За допомогою звичайного LINQ:
//знайти всі парні числа;
//піднести їх до квадрату;
//відсортувати;
//порахувати кількість елементів;
//виміряти час виконання через Stopwatch.
//Виконати ту саму операцію через PLINQ:
//використати AsParallel();
//виміряти час виконання;
//порівняти результат зі звичайним LINQ.
//Додатково:
//використати WithDegreeOfParallelism();
//перевірити роботу з різною кількістю потоків;
//вивести результати у консоль.
//Дослідити порядок елементів:
//виконати запит без AsOrdered();
//виконати запит з AsOrdered();
//порівняти результати.

//Використати WithMergeOptions():

//NotBuffered;
//AutoBuffered;
//FullyBuffered.

//Пояснити різницю у поведінці програми.

//Що має бути в програмі
//генерація великого набору даних;
//LINQ та PLINQ;
//вимірювання часу виконання;
//порівняння продуктивності;
//використання:
//AsParallel();
//AsOrdered();
//WithDegreeOfParallelism();
//WithMergeOptions();
//ForAll().
//Очікуваний результат

//У консолі повинно відображатись:

//час виконання LINQ;
//час виконання PLINQ;
//кількість знайдених елементів;
//результати роботи з різними параметрами паралельності;
//різниця між режимами злиття результатів.



// Synchronous

//Згенерувати список із 10 000 000 випадкових чисел.
//За допомогою звичайного LINQ:
//знайти всі парні числа;
//піднести їх до квадрату;
//відсортувати;
//порахувати кількість елементів;
//виміряти час виконання через Stopwatch.

using System.Diagnostics;


Console.WriteLine("SYNCHRONOUS");
var random = new Random();

var listSync = new List<int>();
for (int i = 0; i < 10_000_000; i++)
{
    listSync.Add(random.Next(0, 10_000));
}

var sw = Stopwatch.StartNew();

var listSorted = listSync
    .Where(x => x % 2 == 0)
    .Select(x => x * x)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"List Count: {listSorted.Count}");
sw.Stop();
Console.WriteLine($"Time elapsed: {sw.ElapsedMilliseconds} ms");


//Виконати ту саму операцію через PLINQ:
//використати AsParallel();
//виміряти час виконання;
//порівняти результат зі звичайним LINQ.
//Додатково:
//використати WithDegreeOfParallelism();
//перевірити роботу з різною кількістю потоків;
//вивести результати у консоль.
//Дослідити порядок елементів:
//виконати запит без AsOrdered();
//виконати запит з AsOrdered();
//порівняти результати.

Console.WriteLine("PARALLEL");
var listParal = new List<int>();
for (int i = 0; i < 10_000_000; i++)
{
    listParal.Add(random.Next(0, 10_000));
}

var sw2 = Stopwatch.StartNew();

var listSorted2 = listParal
    .AsParallel()
    .WithMergeOptions(ParallelMergeOptions.FullyBuffered)
    .WithDegreeOfParallelism(5)
    .Where(x => x % 2 == 0)
    .Select(x => x * x)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"List Count: {listSorted2.Count}");
sw2.Stop();
Console.WriteLine($"Time elapsed: {sw2.ElapsedMilliseconds} ms");