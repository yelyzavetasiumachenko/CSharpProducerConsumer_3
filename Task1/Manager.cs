using System.Collections.Generic;
using System.Threading;

namespace Task1
{
    public class Manager
    {
        // Використовуємо SemaphoreSlim, бо він легший і має властивість CurrentCount
        public SemaphoreSlim Access { get; }
        public SemaphoreSlim Full { get; }
        public SemaphoreSlim Empty { get; }

        public List<string> Storage { get; } = new List<string>();

        public Manager(int storageSize)
        {
            // 1 дозвіл для блокування доступу до списку
            Access = new SemaphoreSlim(1, 1);
            // Кількість вільних місць (спочатку дорівнює розміру сховища)
            Full = new SemaphoreSlim(storageSize, storageSize);
            // Кількість наявних товарів (спочатку 0)
            Empty = new SemaphoreSlim(0, storageSize);
        }
    }
}
