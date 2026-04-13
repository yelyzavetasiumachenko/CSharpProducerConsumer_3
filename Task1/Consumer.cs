using System;
using System.Threading;

namespace Task1
{
    public class Consumer
    {
        private readonly int _id;
        private readonly int _itemNumbers;
        private readonly Manager _manager;

        public Consumer(int id, int itemNumbers, Manager manager)
        {
            _id = id;
            _itemNumbers = itemNumbers;
            _manager = manager;
        }

        public void Run()
        {
            for (int i = 0; i < _itemNumbers; i++)
            {
                // Перевірка: якщо товарів немає, повідомляємо про очікування
                if (_manager.Empty.CurrentCount == 0)
                {
                    Console.WriteLine($"⌛ Сховище ПОРОЖНЄ! Споживач {_id} чекає на новий товар...");
                }

                _manager.Empty.Wait();   // Чекаємо на наявність товару
                _manager.Access.Wait();  // Блокуємо доступ до сховища

                string item = _manager.Storage[0];
                _manager.Storage.RemoveAt(0);

                Console.WriteLine($"🔴 Споживач {_id} ВЗЯВ: {item} | У сховищі: {_manager.Storage.Count}");

                _manager.Access.Release(); // Звільняємо доступ
                _manager.Full.Release();   // Сигналізуємо, що з'явилося вільне місце

                Thread.Sleep(150); // Імітація часу на споживання
            }
        }
    }
}
