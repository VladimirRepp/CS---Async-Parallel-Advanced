
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// ЗАДАЧА:
// Один поток создаёт игровые события.
// Другой поток получает их из очереди и обрабатывает.
// Если очередь пустая, потребитель должен ожидать уведомления.
//
// ТЕОРИЯ:
//
// Monitor.Wait() — освобождает блокировку и переводит
// текущий поток в ожидание.
//
// Monitor.Pulse() — уведомляет один ожидающий поток.
// Monitor.PulseAll() — уведомляет все ожидающие потоки.
//
// После уведомления поток должен повторно получить
// блокировку, прежде чем продолжить выполнение.
//
// ПРЕИМУЩЕСТВА:
// - Можно организовать взаимодействие потоков.
// - Нет необходимости постоянно проверять очередь.
// - Подходит для реализации Producer-Consumer.
//
// НЕДОСТАТКИ:
// - Необходимо правильно организовать условия ожидания.
// - Ошибки могут привести к зависанию.
// - Необходимо учитывать возможность ложных пробуждений.
//
// ВАЖНО:
// Monitor.Wait() необходимо использовать внутри lock.
// Условие ожидания обязательно проверяется в цикле while,
// а не через одиночный if.
//
// Pulse() не передаёт данные, а только отправляет уведомление.

Queue<string> eventQueue = new();

object queueLock = new object();

bool producerFinished = false;

// Производитель игровых событий.
void ProduceEvents()
{
    string[] events =
    {
        "Появился противник",
        "Игрок получил урон",
        "Игрок собрал аптечку",
        "Противник уничтожен",
        "Игрок получил награду"
    };

    foreach (string gameEvent in events)
    {
        Thread.Sleep(700);

        lock (queueLock)
        {
            // Добавляем событие в очередь.
            eventQueue.Enqueue(gameEvent);

            Console.WriteLine(
                $"Создано событие: {gameEvent}");

            // Уведомляем ожидающего потребителя.
            Monitor.Pulse(queueLock);
        }
    }

    lock (queueLock)
    {
        // Сообщаем, что новых событий больше не будет.
        producerFinished = true;

        // Уведомляем потребителя,
        // даже если очередь уже пуста.
        Monitor.PulseAll(queueLock);
    }
}

// Потребитель игровых событий.
void ConsumeEvents()
{
    while (true)
    {
        lock (queueLock)
        {
            // Ожидаем появления события.
            while (eventQueue.Count == 0 && !producerFinished)
            {
                Monitor.Wait(queueLock);
            }

            // Производитель закончил работу,
            // очередь полностью обработана.
            if (eventQueue.Count == 0 && producerFinished)
            {
                break;
            }

            // Извлекаем событие из очереди.
            string gameEvent = eventQueue.Dequeue();

            Console.WriteLine(
                $"Обрабатывается событие: {gameEvent}");
        }

        // Имитация обработки за пределами блокировки.
        Thread.Sleep(300);
    }

    Console.WriteLine("Все события обработаны.");
}

// Запускаем производителя и потребителя.
Task producer = Task.Run(ProduceEvents);
Task consumer = Task.Run(ConsumeEvents);

await Task.WhenAll(producer, consumer);

Console.WriteLine("Система игровых событий завершена.");
