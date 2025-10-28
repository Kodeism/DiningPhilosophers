using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Dining_Philosophers
{
    public class DiningTable
    {
        //ok
        public SemaphoreSlim Waiter { get; private set; }
        public SemaphoreSlim ForkSemaphore { get; private set; }
        public SemaphoreSlim KnifeSemaphore { get; private set; }
        public CancellationTokenSource cts = new CancellationTokenSource();
        public CancellationToken CancellationToken => cts.Token;
        public Fork Fork { get; private set; }
        public Knife Knife { get; private set; }
        public List<Task> tasks = new List<Task>();
        public int MaxDiners { get; private set; }
        public int cancelAfterMilliseconds;
        public DiningTable(int maxDiners, int cancelAfterMilliseconds)
        {
            Waiter = new SemaphoreSlim(maxDiners - 1);
            ForkSemaphore = new SemaphoreSlim(maxDiners / 2);
            KnifeSemaphore = new SemaphoreSlim(maxDiners / 2);
            MaxDiners = maxDiners;
            Fork = new Fork(ForkSemaphore);
            Knife = new Knife(KnifeSemaphore);
            this.cancelAfterMilliseconds = cancelAfterMilliseconds;
        }
        public async void Dine()
        {
            for(int i=0; i<=MaxDiners; i++)
            {
                var philosopher = new Philosopher(i, Fork, Knife, Waiter, CancellationToken);
                tasks.Add(philosopher.DineAsync());
            }
            Task.WaitAll(tasks.ToArray());
            await Task.Delay(cancelAfterMilliseconds);
            CancellationToken.ThrowIfCancellationRequested();
            cts.Cancel();
        }
    }
}
