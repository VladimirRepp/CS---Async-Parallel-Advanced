
using System;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Несколько потоков одновременно оформляют заказы.
// Необходимо безопасно списывать товары со склада.
//
// ТЕОРИЯ:
//
// Monitor — механизм синхронизации,
// позволяющий организовать эксклюзивный доступ
// к участку кода.
//
// Основные методы:
//
// Monitor.Enter() — получить блокировку.
// Monitor.Exit() — освободить блокировку.
// Monitor.TryEnter() — попытаться получить блокировку.
// Monitor.IsEntered() — проверить владение блокировкой.
//
// Оператор lock фактически использует механизм Monitor
// и автоматически освобождает блокировку через finally.
//
// ПРЕИМУЩЕСТВА:
// - Можно вручную управлять получением блокировки.
// - Есть возможность использовать TryEnter().
// - Можно контролировать время ожидания.
//
// НЕДОСТАТКИ:
// - Необходимо самостоятельно освобождать блокировку.
// - Ошибка в логике может привести к зависанию потоков.
//
// ВАЖНО:
// Enter() и Exit() необходимо использовать аккуратно.
// Для гарантированного освобождения применяется try/finally.

int stock = 100;

object stockLock = new object();

void BuyProduct(int orderId, int quantity)
{
    bool lockTaken = false;

    try
    {
        // Пытаемся получить блокировку.
        Monitor.Enter(stockLock, ref lockTaken);

        Console.WriteLine(
            $"Заказ {orderId}: проверка товара.");

        if (stock >= quantity)
        {
            stock -= quantity;

            Console.WriteLine(
                $"Заказ {orderId} оформлен. " +
                $"Остаток: {stock}");
        }
        else
        {
            Console.WriteLine(
                $"Заказ {orderId}: недостаточно товара.");
        }
    }
    finally
    {
        // Освобождаем блокировку,
        // только если действительно получили её.
        if (lockTaken)
        {
            Monitor.Exit(stockLock);
        }
    }
}

// Одновременно обрабатываем три заказа.
Task order1 = Task.Run(() => BuyProduct(1, 30));
Task order2 = Task.Run(() => BuyProduct(2, 50));
Task order3 = Task.Run(() => BuyProduct(3, 40));

await Task.WhenAll(order1, order2, order3);

Console.WriteLine($"Итоговый остаток: {stock}");
