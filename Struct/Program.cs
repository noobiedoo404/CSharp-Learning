namespace Struct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        struct LargeStruct
        {
            public int[] arr;
            public LargeStruct()
            {
                arr = new int[1000000];
            }

            internal void process()
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] += i; //no reason of commenting this line, as it is just a sample code to show the performance difference between struct and class
                }
            }
        }
    }
}
