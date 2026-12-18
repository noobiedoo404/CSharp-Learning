namespace AsynchronousProgramming
{
    internal class AsyncAwaitExamples
    {
        internal async static Task TestAsyncAwait()
        {
            Console.WriteLine("task started");
            await Task.Delay(3000);
            Console.WriteLine("task finished");
        }
    }
}
