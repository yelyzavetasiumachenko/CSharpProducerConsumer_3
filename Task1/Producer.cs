using System;
using System.Threading;

namespace Task1
{
    internal class Producer
    {
        private readonly int _id;
        private readonly int _itemNumbers;
        private readonly Manager _manager;
        private readonly CountdownEvent _countdown;

        public Producer(int id, int itemNumbers, Manager manager, CountdownEvent countdown)
        {
            _id = id;
            _itemNumbers = itemNumbers;
            _manager = manager;
            _countdown = countdown;
        }

        public void Run()
        {
            try
            {
                for (int i = 0; i < _itemNumbers; i++)
                {
                    if (_manager.Full.CurrentCount == 0)
                    {
                        Console.WriteLine($"⏳ Сховище ПОВНЕ! Виробник {_id} очікує звільнення місця...");
                    }

                    _manager.Full.Wait();
                    _manager.Access.Wait();

                    string item = $"Item-{i + 1} (від В{_id})";
                    _manager.Storage.Add(item);

                    Console.WriteLine($"🟢 Виробник {_id} ДОДАВ: {item} | У сховищі: {_manager.Storage.Count}");

                    _manager.Access.Release();
                    _manager.Empty.Release();

                    Thread.Sleep(100);
                }
            }
            finally
            {
                _countdown.Signal();
            }
        }
    }
}