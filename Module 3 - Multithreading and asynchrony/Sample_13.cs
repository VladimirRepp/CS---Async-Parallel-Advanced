using System.Threading.Tasks;

namespace Sinchronization
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await Sample_1();
        }

        #region --- Пример с Потоками ---
        static void Sample_0()
        {
            Thread thread1 = new Thread(LongTimeMethod1);
            Thread thread2 = new Thread(LongTimeMethod2);
            Thread thread3 = new Thread(LongTimeMethod3);

            thread1.Start();
            thread2.Start();
            thread3.Start();

            Console.WriteLine("Главный поток что то еще делает ...");

            thread1.Join();
            thread2.Join();
            thread3.Join();

            Console.WriteLine("Все завершили свою работу!");
        }

        static void LongTimeMethod1()
        {
            Console.WriteLine("Задача LongTimeMethod1 - выполняется");
            Thread.Sleep(10000);
            Console.WriteLine("Задача LongTimeMethod1 - завершена");
        }

        static void LongTimeMethod2()
        {
            Console.WriteLine("Задача LongTimeMethod2 - выполняется");
            Thread.Sleep(10000);
            Console.WriteLine("Задача LongTimeMethod2 - завершена");
        }

        static void LongTimeMethod3()
        {
            Console.WriteLine("Задача LongTimeMethod3 - выполняется");
            Thread.Sleep(10000);
            Console.WriteLine("Задача LongTimeMethod3 - завершена");
        }
        #endregion

        #region --- Пример с Задачами ---
        static async Task Sample_1()
        {
            Task task1 = Task.Run(Method1);
            Task task2 = Task.Run(Method2);
            Task task3 = Task.Run(Method3);

            Console.WriteLine("Главный поток что то делает ...");

            await Task.WhenAll(task1, task2, task3);

            Console.WriteLine("Все задачи завершены!");
        }

        static void Method1()
        {
            Console.WriteLine("Задача Method1 - выполняется");
            Thread.Sleep(1000);
            Console.WriteLine("Задача Method1 - завершена");
        }

        static void Method2()
        {
            Console.WriteLine("Задача Method2 - выполняется");
            Thread.Sleep(1000);
            Console.WriteLine("Задача Method2 - завершена");
        }

        static void Method3()
        {
            Console.WriteLine("Задача Method3 - выполняется");
            Thread.Sleep(1000);
            Console.WriteLine("Задача Method3 - завершена");
        }
        #endregion
    }
}
