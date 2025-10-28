using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dining_Philosophers
{
    public class Philosopher
    {
        public int Id { get; set; }
        public Fork Fork { get; set; }
        public Knife Knife { get; set; }
        public SemaphoreSlim Waiter { get; set; }
        public CancellationToken Token { get; set; }
        public Philosopher(int id, Fork fork, Knife knife, SemaphoreSlim waiter, CancellationToken token)
        {
            Id = id;
            Fork = fork;
            Knife = knife;
            Waiter = waiter;
            Token = token;
        }
        public async Task DineAsync()
        {
            while (!Token.IsCancellationRequested)
            {
                await ThinkAsync();
                await EatAsync();
            }
        }
        public async Task EatAsync()
        {
            await Waiter.WaitAsync();
            string personId = $"Philosopher {Id}";
            await Fork.PickUpAsync(personId);
            await Knife.PickUpAsync(personId);
            Console.WriteLine($"{personId} is eating");
            await Task.Delay(2000,Token);
            await Knife.PutDownAsync(personId);
            await Fork.PutDownAsync(personId);
            Waiter.Release();
        }
        public async Task ThinkAsync()
        {
            Console.WriteLine($"Philosopher {Id} is thinking");
            await Task.Delay(1000,Token);
        }
    }
}
