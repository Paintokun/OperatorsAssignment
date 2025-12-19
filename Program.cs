using System;

namespace OperatorsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // creating first employee
            Employee emp1 = new Employee();
            emp1.Id = 1;
            emp1.FirstName = "Sample";
            emp1.LastName = "Student";

            // creating second employee
            // using different names on purpose to show that the comparison
            Employee emp2 = new Employee();
            emp2.Id = 1;
            emp2.FirstName = "Another";
            emp2.LastName = "Person";

            // comparing the two employees
            bool areEqual = emp1 == emp2;

            // printing the result
            Console.WriteLine("Employees are equal: " + areEqual);

            // keeps the console open
            Console.ReadLine();
        }
    }
}
