using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dining_Philosophers
{
    public class Knife
    {
        public SemaphoreSlim Semaphore { get; private set; }
        public Knife(SemaphoreSlim semaphore)
        {
            Semaphore = semaphore;
        }
        public async Task PickUpAsync(string personId)
        {
            Semaphore.Wait();
            await Task.Run(() => Console.WriteLine($"{personId} picked up knife"));
        }
        public async Task PutDownAsync(string personId)
        {
            await Task.Run(() => Console.WriteLine($"{personId} put down knife"));
            Semaphore.Release();
        }
    }
}
