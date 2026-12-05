
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Реализовать многопоточный игровой инвентарь.
//
// Условия:
// 1. Не более двух операций одновременно.
// 2. Нельзя списать отсутствующие предметы.
// 3. Изменение инвентаря должно быть безопасным.
//
// ТЕОРИЯ:
//
// В этом примере используются два механизма.
//
// SemaphoreSlim:
// Ограничивает количество одновременно выполняемых
// операций изменения инвентаря.
//
// lock:
// Защищает общую коллекцию от одновременного изменения.
//
// Почему используются оба механизма?
//
// SemaphoreSlim отвечает за ограничение нагрузки.
// lock отвечает за безопасность общих данных.
//
// ПРЕИМУЩЕСТВА:
// - Можно разделить обязанности механизмов синхронизации.
// - Контролируется количество параллельных операций.
// - Общие данные защищены от Race Condition.
//
// НЕДОСТАТКИ:
// - Код становится сложнее.
// - Необходимо соблюдать единый порядок получения блокировок.
// - Избыточная синхронизация снижает производительность.
//
// ВАЖНО:
// Не следует выполнять await внутри lock.
// Оператор lock не поддерживает асинхронное ожидание.
//
// В этом примере SemaphoreSlim используется для ожидания,
// а lock — только для короткого изменения коллекции.

Dictionary<string, int> inventory = new()
{
    ["Potion"] = 10,
    ["Sword"] = 2,
    ["Key"] = 5
};

// Ограничиваем количество одновременных операций.
using SemaphoreSlim operationLimit = new(2, 2);

// Защищаем общую коллекцию.
object inventoryLock = new object();

async Task ChangeInventoryAsync(
    string item,
    int amount,
    string operationName)
{
    // Получаем разрешение на выполнение операции.
    await operationLimit.WaitAsync();

    try
    {
        Console.WriteLine(
            $"{operationName}: операция начата.");

        // Имитируем подготовку операции.
        await Task.Delay(500);

        lock (inventoryLock)
        {
            if (!inventory.ContainsKey(item))
            {
                Console.WriteLine(
                    $"Предмет {item} отсутствует в инвентаре.");

                return;
            }

            int currentAmount = inventory[item];

            int newAmount = currentAmount + amount;

            if (newAmount < 0)
            {
                Console.WriteLine(
                    $"{operationName}: недостаточно предметов.");

                return;
            }

            // Безопасно изменяем количество предметов.
            inventory[item] = newAmount;

            Console.WriteLine(
                $"{operationName}: {item}, " +
                $"новое количество: {newAmount}");
        }
    }
    finally
    {
        // Возвращаем разрешение.
        operationLimit.Release();
    }
}

// Создаём несколько независимых операций.
Task[] operations =
{
    // Получение предметов.
    ChangeInventoryAsync(
        "Potion", 5, "Получение награды"),

    // Использование предметов.
    ChangeInventoryAsync(
        "Potion", -3, "Использование зелий"),

    // Продажа предметов.
    ChangeInventoryAsync(
        "Sword", -1, "Продажа меча"),

    // Получение ключей.
    ChangeInventoryAsync(
        "Key", 3, "Получение ключей"),

    // Попытка использовать слишком много предметов.
    ChangeInventoryAsync(
        "Potion", -100, "Использование предметов")
};

// Ожидаем завершения всех операций.
await Task.WhenAll(operations);

// Выводим итоговый инвентарь.
Console.WriteLine("\nИтоговый инвентарь:");

lock (inventoryLock)
{
    foreach (var item in inventory)
    {
        Console.WriteLine(
            $"{item.Key}: {item.Value}");
    }
}

Console.WriteLine("Все операции завершены.");
