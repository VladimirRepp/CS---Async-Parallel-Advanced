
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Создать базу игровых предметов.
// Разрешить нескольким потокам одновременно читать данные.
// Изменение базы должно выполняться эксклюзивно.
//
// ТЕОРИЯ:
//
// ReaderWriterLockSlim — механизм синхронизации,
// который разделяет доступ на два режима:
//
// ReadLock — режим чтения.
// Несколько потоков могут одновременно читать данные.
//
// WriteLock — режим записи.
// Только один поток может изменять данные.
// Во время записи другие читатели и писатели ожидают.
//
// ПРЕИМУЩЕСТВА:
// - Эффективен, когда чтений значительно больше, чем записей.
// - Позволяет нескольким потокам читать одновременно.
// - Обеспечивает эксклюзивную запись.
//
// НЕДОСТАТКИ:
// - Сложнее обычного lock.
// - Необходимо правильно освобождать блокировки.
// - При частых записях может не дать преимущества.
//
// ВАЖНО:
// Для каждого успешно полученного режима блокировки
// необходимо вызвать соответствующий Exit-метод.
// Используем try/finally.
//
// Не следует одновременно входить в разные режимы
// без понимания правил повышения и понижения блокировок.

Dictionary<string, int> weapons = new()
{
    ["Pistol"] = 20,
    ["Rifle"] = 50,
    ["Shotgun"] = 80
};

ReaderWriterLockSlim rwLock = new();

void ReadWeapon(string name)
{
    rwLock.EnterReadLock();

    try
    {
        if (weapons.TryGetValue(name, out int damage))
        {
            Console.WriteLine(
                $"{name}: урон {damage}");
        }
        else
        {
            Console.WriteLine($"{name}: предмет не найден.");
        }
    }
    finally
    {
        rwLock.ExitReadLock();
    }
}

void UpdateWeapon(string name, int damage)
{
    rwLock.EnterWriteLock();

    try
    {
        weapons[name] = damage;

        Console.WriteLine(
            $"{name}: характеристики обновлены.");
    }
    finally
    {
        rwLock.ExitWriteLock();
    }
}

// Несколько операций чтения.
Task read1 = Task.Run(() => ReadWeapon("Pistol"));
Task read2 = Task.Run(() => ReadWeapon("Rifle"));
Task read3 = Task.Run(() => ReadWeapon("Shotgun"));

// Изменение характеристик.
Task write = Task.Run(
    () => UpdateWeapon("Rifle", 70));

// Дополнительные операции чтения.
Task read4 = Task.Run(() => ReadWeapon("Rifle"));

await Task.WhenAll(read1, read2, read3, write, read4);

rwLock.Dispose();

Console.WriteLine("Работа с базой предметов завершена.");
