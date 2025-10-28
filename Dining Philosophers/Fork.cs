using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dining_Philosophers
{
    public class Fork
    {
        public SemaphoreSlim Semaphore { get; private set; } 
        public Fork(SemaphoreSlim semaphore)
        {
            Semaphore = semaphore;
        }
        public async Task PickUpAsync(string personId)
        {
            Semaphore.WaitAsync();
            await Task.Run(() => Console.WriteLine($"{personId} picked up fork"));
        }
        public async Task PutDownAsync(string personId)
        {
            await Task.Run(() => Console.WriteLine($"{personId} put down fork"));
            Semaphore.Release();
        }
    }
}
