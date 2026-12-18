using LINQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    internal class WhereExamples
    {
        public List<Employee> Run ( List<Employee> employees)
        {
            return employees.Where(x => x.Salary > 50000).ToList(); //ToList() materializes the content
        }

        public IEnumerable<Employee> RunV2(List<Employee> employees)
        {

            return employees.Where(x => x.Salary < 30000);
        }


        //following will throw InvalidCastException at runtime not at compile time
        //public List<Employee> RunNotPossible(List<Employee> employees)
        //{
        //    return (List<Employee>)employees.Where(x => x.Salary < 30000);
        //}
    }
}
