using System;
using System.Threading;

namespace Task1
{
    public class Producer
    {
        private readonly int _id;
        private readonly int _itemNumbers;
        private readonly Manager _manager;

        public Producer(int id, int itemNumbers, Manager manager)
        {
            _id = id;
            _itemNumbers = itemNumbers;
            _manager = manager;
        }

        public void Run()
        {
            for (int i = 0; i < _itemNumbers; i++)
            {
                // Перевірка: якщо вільних місць немає (CurrentCount == 0), повідомляємо про очікування
                if (_manager.Full.CurrentCount == 0)
                {
                    Console.WriteLine($"⏳ Сховище ПОВНЕ! Виробник {_id} очікує звільнення місця...");
                }

                _manager.Full.Wait();   // Чекаємо на вільне місце
                _manager.Access.Wait(); // Блокуємо доступ до сховища

                // Створюємо товар із "підписом" виробника
                string item = $"Item-{i + 1} (від В{_id})";
                _manager.Storage.Add(item);

                Console.WriteLine($"🟢 Виробник {_id} ДОДАВ: {item} | У сховищі: {_manager.Storage.Count}");

                _manager.Access.Release(); // Звільняємо доступ
                _manager.Empty.Release();  // Сигналізуємо, що з'явився товар

                Thread.Sleep(100); // Імітація часу на виробництво
            }
        }
    }
}