namespace AsynchronousProgramming
{
    internal class Program
    {
        internal async static Task Main(string[] args)
        {
            ThreadExamples.TestThread("Main Method");
            TaskExamples.TestTask("Main Method");
            TaskExamples.TestTaskV2();
            await AsyncAwaitExamples.TestAsyncAwait();
            Console.WriteLine("Main finished");
        }

        //static void Main(string[] args)
        //{
        //    ThreadExamples.TestThread("Main Method");
        //    TaskExamples.TestTask("Main Method");
        //    TaskExamples.TestTaskV2();
        //    Console.WriteLine("Main finished");
        //}




    }
}
