namespace AsynchronousProgramming
{
    internal class ThreadExamples
    {
        internal static void TestThread(string args)
        {
            var thread = new Thread(() =>
            {
                Console.WriteLine($"Thread executing called from {args}");
            });
            thread.Start();
        }
    }
}
