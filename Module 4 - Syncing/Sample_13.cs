
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Реализовать каталог товаров интернет-магазина.
// Покупатели читают цены, администратор их изменяет.
//
// ТЕОРИЯ:
//
// В коммерческих системах чтение данных часто происходит
// значительно чаще, чем изменение.
//
// Например:
// 100 покупателей могут просматривать каталог,
// пока администратор обновляет информацию о товарах.
//
// ReaderWriterLockSlim позволяет:
// - Нескольким потокам одновременно читать данные.
// - Только одному потоку изменять данные.
// - Запрещать чтение во время эксклюзивной записи.
//
// Основные методы:
//
// EnterReadLock() — вход в режим чтения.
// ExitReadLock() — выход из режима чтения.
// EnterWriteLock() — вход в режим записи.
// ExitWriteLock() — выход из режима записи.
//
// ПРЕИМУЩЕСТВА:
// - Эффективен при преобладании чтения.
// - Не блокирует всех читателей при обычном чтении.
// - Защищает структуру данных.
//
// НЕДОСТАТКИ:
// - Сложнее в использовании, чем lock.
// - Частые изменения могут снизить эффективность.
// - Необходимо следить за временем жизни блокировки.
//
// ВАЖНО:
// Не следует использовать ReaderWriterLockSlim автоматически
// для каждой коллекции.
// При небольшом количестве операций обычный lock
// может оказаться проще и эффективнее.

Dictionary<int, string> products = new()
{
    [1] = "Игровая клавиатура",
    [2] = "Игровая мышь",
    [3] = "Игровые наушники"
};

ReaderWriterLockSlim catalogLock = new();

void ViewProduct(int customerId, int productId)
{
    catalogLock.EnterReadLock();

    try
    {
        if (products.TryGetValue(productId, out string? name))
        {
            Console.WriteLine(
                $"Покупатель {customerId}: {name}");
        }
        else
        {
            Console.WriteLine(
                $"Покупатель {customerId}: товар не найден.");
        }
    }
    finally
    {
        catalogLock.ExitReadLock();
    }
}

void UpdateProduct(int productId, string newName)
{
    catalogLock.EnterWriteLock();

    try
    {
        products[productId] = newName;

        Console.WriteLine(
            $"Администратор обновил товар: {newName}");
    }
    finally
    {
        catalogLock.ExitWriteLock();
    }
}

// Покупатели одновременно просматривают каталог.
Task[] customerTasks = new Task[10];

for (int i = 0; i < customerTasks.Length; i++)
{
    int customerId = i + 1;

    customerTasks[i] = Task.Run(
        () => ViewProduct(customerId, 1));
}

// Администратор обновляет каталог.
Task adminTask = Task.Run(
    () => UpdateProduct(1, "Механическая клавиатура"));

// Дожидаемся всех операций.
await Task.WhenAll(customerTasks);
await adminTask;

// Проверяем результат обновления.
ViewProduct(0, 1);

catalogLock.Dispose();

Console.WriteLine("Работа каталога завершена.");
