
using System;
using System.Threading.Tasks;

// ЗАДАЧА:
// Одновременно загрузить три набора игровых данных.
// Продолжить запуск игры только после завершения всех загрузок.
//
// ТЕОРИЯ:
//
// Task.WhenAll() создаёт задачу, которая завершается,
// когда завершились все переданные ей задачи.
//
// Если операции независимы, их можно запустить,
// не ожидая завершения предыдущей.
//
// ВАЖНО:
// Правильная последовательность:
// 1. Запустить все операции.
// 2. Сохранить возвращённые Task.
// 3. Дождаться их завершения через WhenAll.
//
// Если написать await перед каждой операцией,
// они будут выполняться последовательно.
//
// ПРЕИМУЩЕСТВА:
// - Позволяет одновременно ожидать несколько операций.
// - Сокращает общее время ожидания независимых I/O-операций.
// - Удобно организует загрузку нескольких ресурсов.
//
// НЕДОСТАТКИ:
// - При ошибке одной операции общий WhenAll завершится
//   с исключением после завершения всех переданных задач.
// - Нужно учитывать потребление ресурсов.
// - Не все операции можно безопасно запускать одновременно.
//
// ВАЖНО:
// Task.WhenAll не гарантирует, что задачи выполняются
// на разных потоках. В данном примере это асинхронные задержки.

async Task<string> LoadPlayerAsync()
{
    Console.WriteLine("Загрузка персонажа...");

    await Task.Delay(2000);

    Console.WriteLine("Персонаж загружен.");

    return "Player: Alex";
}

async Task<string> LoadLevelsAsync()
{
    Console.WriteLine("Загрузка уровней...");

    await Task.Delay(3000);

    Console.WriteLine("Уровни загружены.");

    return "Levels: 10";
}

async Task<string> LoadInventoryAsync()
{
    Console.WriteLine("Загрузка инвентаря...");

    await Task.Delay(1500);

    Console.WriteLine("Инвентарь загружен.");

    return "Inventory: 25 items";
}

// Запускаем все операции, не ожидая каждую отдельно.
Task<string> playerTask = LoadPlayerAsync();
Task<string> levelsTask = LoadLevelsAsync();
Task<string> inventoryTask = LoadInventoryAsync();

// Ожидаем завершения всех операций.
string[] results = await Task.WhenAll(
    playerTask,
    levelsTask,
    inventoryTask);

// Получаем результаты.
Console.WriteLine("\nВсе данные загружены!");

foreach (string result in results)
{
    Console.WriteLine(result);
}

Console.WriteLine("Игра готова к запуску.");
