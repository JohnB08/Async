using System.Threading.Tasks;

namespace Async.Models;

public static class CounterService
{
    public static void CountTwoCountersWithThread()
    {
        var counter1 = new Counter("Counter 1", 3, 300);
        var counter2 = new Counter("Counter 2", 5, 100);

        var thread1 = new Thread(ThreadCounter);
        var thread2 = new Thread(ThreadCounter);

        thread1.Start(counter1);
        thread2.Start(counter2);

        thread1.Join();
        thread2.Join();

        Console.WriteLine("Both Threads are finished!");

    }

    public static Task CountTwoCountersWithTwoTasks()
    {
        var masterTcs = new TaskCompletionSource<bool>();
        var counter1 = new Counter("Counter 1", 3, 300);
        var counter2 = new Counter("Counter 2", 5, 100);

        var task1 = CountWithCompletionSource(counter1);
        var task2 = CountWithCompletionSource(counter2);

        Task.WhenAll(task1, task2).ContinueWith(allTasks =>
        {
            if (allTasks.IsFaulted)
            {
                masterTcs.SetException(allTasks.Exception);
            }
            else
            {
                Console.WriteLine("All Tasks Completed!");
                masterTcs.SetResult(true);
            }
        });

        return masterTcs.Task;
    }

    public static async Task CountUsingAsyncAwait()
    {
        var counter1 = new Counter("Counter 1", 3, 300);
        var counter2 = new Counter("Counter 2", 5, 100);

        var task1 = CountCounterUsingAsyncTask(counter1);
        var task2 = CountCounterUsingAsyncTask(counter2);

        await Task.WhenAll(task1, task2);

        Console.WriteLine("Tasks are complete!");
        
    }

    private static void ThreadCounter(object? state)
    {
        var counter = (Counter)state!;

        Console.WriteLine($"Thread {counter.Name}: started...");

        for (var i = 1; i <= counter.Max; i++)
        {
            Thread.Sleep(counter.Delay);
            Console.WriteLine($"{counter.Name} has counted {i} of {counter.Max}...");
        }
        Console.WriteLine($"Thread {counter.Name} has finished...");
    }
    
    private static Task CountWithCompletionSource(Counter counter)
    {
        var tsc = new TaskCompletionSource();

        Task.Run(() =>
        {
            try
            {
                CountWithTaskUsingAwaiter(counter, tsc);
            }
            catch (Exception e)
            {
                tsc.SetException(e);
            }
        });
        return tsc.Task;
    }

    private static void CountWithTaskUsingAwaiter(Counter counter, TaskCompletionSource tsc)
    {
        int currentCount = 1;

        Console.WriteLine($"Task {counter.Name}: started...");

        void CountContinuation()
        {
            try
            {
                if (currentCount <= counter.Max)
                {
                    var delayTask = Task.Delay(counter.Delay);

                    Console.WriteLine($"{counter.Name} has counted {currentCount} of {counter.Max}...");

                    var awaiter = delayTask.GetAwaiter();

                    awaiter.OnCompleted(() =>
                    {
                        Console.WriteLine($"{counter.Name} has resumed after a delay..");

                        currentCount++;

                        CountContinuation();
                    });
                }
                else
                {
                    Console.WriteLine($"Task {counter.Name} has completed...");
                    tsc.SetResult();
                }
            }
            catch (Exception ex)

            {
                Console.WriteLine($"We encounted an error");
                tsc.SetException(ex);
            }
        }
        CountContinuation();
    }
    
    private static async Task CountCounterUsingAsyncTask(Counter counter)
    {
        Console.WriteLine($"Task {counter.Name}: started...");

        for (var i = 1; i <= counter.Max; i++)
        {
            await Task.Delay(counter.Delay);
            Console.WriteLine($"{counter.Name} has counted {i} of {counter.Max}...");
        }
        Console.WriteLine($"Async Task {counter.Name} has completed...");
    }
}