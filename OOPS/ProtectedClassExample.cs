namespace OOPS
{
    public class ProtectedClassExample
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var obj = new ProtectedClass();
            obj.DoSomething();
        }

        protected class ProtectedClass
        {
            internal void DoSomething()
            {
                Console.WriteLine("Calling from Protected Class");
            }
        }
    }

    internal class DerivedClass : ProtectedClassExample
    {
        //var obj = new ProtectedClass(); //var not allowed here as the contextual keyword 'var' may only appear within a local variable declaration.

        static void Main(string[] args)
        {
            ProtectedClass obj = new ProtectedClass();
            obj.DoSomething();
        }
    }


    internal class Foo : DerivedClass
    {
        //var obj = new ProtectedClass(); //var not allowed here as the contextual keyword 'var' may only appear within a local variable declaration.

        static void Main(string[] args)
        {
            ProtectedClass obj = new ProtectedClass();
            obj.DoSomething();
        }
    }

}
