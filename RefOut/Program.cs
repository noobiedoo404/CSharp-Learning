namespace RefOut
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public int ProcessInt(ref int a)
        {
            a = 10 * a;
            return a;
        }

        public bool ProcessString(string str, out int value, out bool status)
        {
            status = int.TryParse(str, out value);
            return status;
        }

        public bool ProcessFinalResult(ref int processedInt, ref int processedString, out int value, out bool status)
        {
            value = processedInt + processedString;
            status = value > 1000;
            return status;
        }

        public void TwoOutParameters(out int value, out bool status)
        {
            value = 10 + 1;
            status = true;
        }


        public bool Calculator(int a, int b, out int sum, out int subtraction, out int multiplication, out int division)
        {
            sum = a + b;
            subtraction = a - b;
            multiplication = a * b;
            division = a / b;
            return true;
        }
    }
}
