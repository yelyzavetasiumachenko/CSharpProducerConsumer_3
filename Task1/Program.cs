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
            int storageSize = 10;       // Максимальна місткість
            int totalItems = 8;       // Загальна кількість продукції
            int producersCount = 1;    // Кількість Виробників
            int consumersCount = 4;    // Кількість Споживачів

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

            List<Thread> threads = new List<Thread>();

            // Створюємо потоки Виробників
            for (int i = 0; i < producersCount; i++)
            {
                Console.WriteLine($"Виробник {i + 1} має виробити: {producerTasks[i]}");
                Producer producer = new Producer(i + 1, producerTasks[i], manager);
                threads.Add(new Thread(producer.Run)); // Додаємо в список, але ще не Start()
            }

            // Створюємо потоки Споживачів
            for (int i = 0; i < consumersCount; i++)
            {
                Console.WriteLine($"Споживач {i + 1} має спожити: {consumerTasks[i]}");
                Consumer consumer = new Consumer(i + 1, consumerTasks[i], manager);
                threads.Add(new Thread(consumer.Run)); // Додаємо в список
            }

            Console.WriteLine("-----------------------------------");

            // Даємо команду "Старт" усім одночасно
            foreach (Thread t in threads)
            {
                t.Start();
            }

            // Очікування завершення всіх потоків
            foreach (Thread t in threads)
            {
                t.Join();
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Роботу завершено коректно. Всі елементи вироблено та спожито.");
            Console.WriteLine($"Залишок у сховищі: {manager.Storage.Count}");
        }

        //private void Starter(int storageSize, int totalItems, int producersCount, int consumersCount)
        //{
        //    Manager manager = new Manager(storageSize);

        //    // Розподіляємо загальну кількість продукції між потоками
        //    int[] producerTasks = DistributeItems(totalItems, producersCount);
        //    int[] consumerTasks = DistributeItems(totalItems, consumersCount);

        //    List<Thread> threads = new List<Thread>();

        //    // Створення та запуск потоків Виробників
        //    for (int i = 0; i < producersCount; i++)
        //    {
        //        Console.WriteLine($"Виробник {i + 1} має виробити: {producerTasks[i]}");
        //        Producer producer = new Producer(i + 1, producerTasks[i], manager);
        //        Thread t = new Thread(producer.Run);
        //        threads.Add(t);
        //        t.Start();
        //    }

        //    // Створення та запуск потоків Споживачів
        //    for (int i = 0; i < consumersCount; i++)
        //    {
        //        Console.WriteLine($"Споживач {i + 1} має спожити: {consumerTasks[i]}");
        //        Consumer consumer = new Consumer(i + 1, consumerTasks[i], manager);
        //        Thread t = new Thread(consumer.Run);
        //        threads.Add(t);
        //        t.Start();
        //    }

        //    Console.WriteLine("-----------------------------------");

        //    // Очікування завершення всіх потоків (аналог thread.join() у Java)
        //    foreach (Thread t in threads)
        //    {
        //        t.Join();
        //    }

        //    Console.WriteLine("-----------------------------------");
        //    Console.WriteLine("Роботу завершено коректно. Всі елементи вироблено та спожито.");
        //    Console.WriteLine($"Залишок у сховищі: {manager.Storage.Count}");
        //}

        // Метод для рівномірного розподілу продукції між потоками (як у Java)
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