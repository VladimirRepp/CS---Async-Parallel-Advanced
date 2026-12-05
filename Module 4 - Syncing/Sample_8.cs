
using System;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Запустить обработку 10 NPC.
// Одновременно разрешить обработку только трёх.
//
// ТЕОРИЯ:
//
// SemaphoreSlim — примитив синхронизации,
// который ограничивает количество потоков или задач,
// одновременно получающих доступ к ресурсу.
//
// SemaphoreSlim(3, 3):
// 3 — начальное количество разрешений.
// 3 — максимальное количество разрешений.
//
// WaitAsync() — асинхронно ожидает свободное разрешение.
// Release() — возвращает разрешение.
//
// В отличие от lock, SemaphoreSlim позволяет
// одновременно допустить несколько операций.
//
// ПРЕИМУЩЕСТВА:
// - Ограничивает параллельную нагрузку.
// - Поддерживает асинхронное ожидание.
// - Удобен при работе с ограниченными ресурсами.
//
// НЕДОСТАТКИ:
// - Необходимо контролировать количество Release().
// - Ошибки управления могут привести к зависанию.
// - Не защищает произвольные общие данные автоматически.
//
// ВАЖНО:
// Release() помещается в finally.
// SemaphoreSlim можно освобождать из другого потока,
// в отличие от Mutex и Monitor.

using SemaphoreSlim semaphore = new(3, 3);

async Task ProcessNpcAsync(int npcId)
{
    // Ожидаем свободное разрешение.
    await semaphore.WaitAsync();

    try
    {
        Console.WriteLine(
            $"NPC {npcId}: начал обработку.");

        // Имитируем вычисление поведения NPC.
        await Task.Delay(2000);

        Console.WriteLine(
            $"NPC {npcId}: обработка завершена.");
    }
    finally
    {
        // Освобождаем одно разрешение.
        semaphore.Release();
    }
}

// Создаём задачи для 10 NPC.
Task[] tasks = new Task[10];

for (int i = 0; i < tasks.Length; i++)
{
    int npcId = i + 1;

    tasks[i] = ProcessNpcAsync(npcId);
}

// Ожидаем завершения всех задач.
await Task.WhenAll(tasks);

Console.WriteLine("Все NPC обработаны.");
