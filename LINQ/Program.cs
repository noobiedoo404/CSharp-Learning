using LINQ.Models;

namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //get employees
            var employees = EmployeeService.GetEmployees();

            foreach (var emp in employees)
            {
                //string interpolation
                Console.WriteLine($"Employee name : {emp.Name} and Salary : {emp.Salary}");

                //place holders with String.Format
                //Console.WriteLine("Employee name : {0} and Salary : {1}", emp.Name, emp.Salary);

            }

            //0. basics -> IEnumerables
            var res = IEnumerableIQueryable.IEnumerableExample();

            //foreach let's you ienumerate over enumerables
            foreach (var i in res)
            {
                Console.WriteLine(i);
            }


            //to materialize it, we have to do ToList(), then we can access it
            Console.WriteLine(res.ToList()[1]);



            //1. where

            var whereObj = new WhereExamples();

            // without deffered execution
            var l3 = whereObj.Run(employees);
            foreach (var emp in l3)
            {
                Console.WriteLine("L3 Employee name : {0} and Salary : {1}", emp.Name, emp.Salary);

            }

            // implementing deffered/lazy execution
            var l1 = whereObj.RunV2(employees);
            foreach (var emp in l1)
            {
                Console.WriteLine($"L1 Employee name : {emp.Name} and Salary : {emp.Salary}");
            }


            //2. select

            //as its a static class
            SelectExamples.Run(employees);


            



        }
    }
}
