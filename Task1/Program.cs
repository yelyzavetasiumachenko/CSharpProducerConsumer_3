using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            int storageSize = 10;
            int totalItems = 8;
            int producersCount = 1;
            int consumersCount = 4;

            Console.WriteLine($"Початок роботи. Сховище: {storageSize}, Продукції: {totalItems}\n");

            Program program = new Program();
            program.Starter(storageSize, totalItems, producersCount, consumersCount);

            Console.ReadKey();
        }

        private void Starter(int storageSize, int totalItems, int producersCount, int consumersCount)
        {
            Manager manager = new Manager(storageSize);

            int[] producerTasks = DistributeItems(totalItems, producersCount);
            int[] consumerTasks = DistributeItems(totalItems, consumersCount);

            // СТВОРЮЄМО ЛІЧИЛЬНИК на загальну кількість потоків
            int totalThreads = producersCount + consumersCount;
            CountdownEvent countdown = new CountdownEvent(totalThreads);

            List<Thread> threads = new List<Thread>();

            // Створюємо потоки Виробників
            for (int i = 0; i < producersCount; i++)
            {
                Console.WriteLine($"Виробник {i + 1} має виробити: {producerTasks[i]}");
                // Передаємо countdown у конструктор
                Producer producer = new Producer(i + 1, producerTasks[i], manager, countdown);
                threads.Add(new Thread(producer.Run));
            }

            // Створюємо потоки Споживачів
            for (int i = 0; i < consumersCount; i++)
            {
                Console.WriteLine($"Споживач {i + 1} має спожити: {consumerTasks[i]}");
                // Передаємо countdown у конструктор
                Consumer consumer = new Consumer(i + 1, consumerTasks[i], manager, countdown);
                threads.Add(new Thread(consumer.Run));
            }

            Console.WriteLine("-----------------------------------");

            // Даємо команду "Старт" усім одночасно
            foreach (Thread t in threads)
            {
                t.Start();
            }

            // 2. ЗАМІНА JOIN: Головний потік чекає, поки лічильник не дійде до 0
            countdown.Wait();

            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Роботу завершено коректно. Всі елементи вироблено та спожито.");
            Console.WriteLine($"Залишок у сховищі: {manager.Storage.Count}");
        }

        private int[] DistributeItems(int totalItems, int entitiesCount)
        {
            int[] distribution = new int[entitiesCount];
            int baseTask = totalItems / entitiesCount;
            int remainder = totalItems % entitiesCount;

            for (int i = 0; i < entitiesCount; i++)
            {
                distribution[i] = baseTask + (i < remainder ? 1 : 0);
            }
            return distribution;
        }
    }
}