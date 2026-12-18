using LINQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ;

public static class EmployeeService
{
    public static List<Employee> GetEmployees()
    {
        var employees = new List<Employee>() { 
            new Employee(){ Id = 1, Name = "Partha", Department = "Chemistry", Salary = 50, IsActive = true },
            new Employee() { Id = 2, Name = "Dishani", Department = "Mathematics", Salary = 150, IsActive = true },
            new Employee() { Id = 3, Name = "Kalyan", Department = "English", Salary = 100, IsActive = true },
            new Employee() { Id = 4, Name = "Bandana", Department = "Biology", Salary = 100, IsActive = true },
            new Employee() { Id = 5, Name = "Aishi", Department = "Cartoon", Salary = 10, IsActive = true }
        };

        return employees;
    }
}