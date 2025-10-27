// See https://aka.ms/new-console-template for more information
/* Console.WriteLine("Hello, World!");
Console.WriteLine("Second instruction");

var secondComputeThread = new Thread(WriteInstructionForSecondThread);
secondComputeThread.Start();

WriteInstructionForSecondThread();


Console.WriteLine("I want to be printed as fast as possible");

static void WriteInstructionForSecondThread()
{
    for (var i = 0; i < 1000; i++) Console.WriteLine(i);
} */

/* Vi skal ta å se på forskjellige måter å lage asynkron kode på. */

using Async.Models;

CounterService.CountTwoCountersWithThread();

await CounterService.CountTwoCountersWithTwoTasks();

await CounterService.CountUsingAsyncAwait();