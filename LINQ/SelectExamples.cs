using LINQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ;

public static class SelectExamples
{
    public static void Run(List<Employee> employees)
    {
        var employeeNames = employees.Select(emp => emp.Name);

        foreach (var name in employeeNames)
        {
            Console.WriteLine(name);
        }
    }
}