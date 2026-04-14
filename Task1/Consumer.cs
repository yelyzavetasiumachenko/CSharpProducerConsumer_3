using System;
using System.Threading;

namespace Task1
{
    internal class Consumer
    {
        private readonly int _id;
        private readonly int _itemNumbers;
        private readonly Manager _manager;
        private readonly CountdownEvent _countdown;

        public Consumer(int id, int itemNumbers, Manager manager, CountdownEvent countdown)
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
                    if (_manager.Empty.CurrentCount == 0)
                    {
                        Console.WriteLine($"⌛ Сховище ПОРОЖНЄ! Споживач {_id} чекає на новий товар...");
                    }

                    _manager.Empty.Wait();
                    _manager.Access.Wait();

                    string item = _manager.Storage[0];
                    _manager.Storage.RemoveAt(0);

                    Console.WriteLine($"🔴 Споживач {_id} ВЗЯВ: {item} | У сховищі: {_manager.Storage.Count}");

                    _manager.Access.Release();
                    _manager.Full.Release();

                    Thread.Sleep(150);
                }
            }
            finally
            {
                _countdown.Signal();
            }
        }
    }
}