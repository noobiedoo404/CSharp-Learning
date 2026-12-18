namespace OOPS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }


    public class AccessibilityChecker
    {
        private void inside()
        {
            Console.WriteLine("Hello from internal method");
        }
    }
}
