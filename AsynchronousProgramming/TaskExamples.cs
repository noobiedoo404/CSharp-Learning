namespace AsynchronousProgramming
{
    internal class TaskExamples
    {
        internal static void TestTask(string args)
        {
            var task = new Task(() =>
            {
                Console.WriteLine($"Task executing called from {args}");
            });
            task.Start();
        }

        internal static void TestTaskV2()
        { 
            Task task = Task.Run(() =>
            {
                Console.WriteLine("Working on Task");
            });

            task.Wait();
        }
    }
}
