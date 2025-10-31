using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagementAndAnalytics
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int Experience { get; set; } // in years
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Seed employees
            List<Employee> employees = new List<Employee>()
            {
                new Employee { Id = 1, Name = "Alice", Department = "IT", Salary = 75000, Experience = 6 },
                new Employee { Id = 2, Name = "Bob", Department = "HR", Salary = 48000, Experience = 4 },
                new Employee { Id = 3, Name = "Charlie", Department = "Finance", Salary = 92000, Experience = 10 },
                new Employee { Id = 4, Name = "David", Department = "IT", Salary = 55000, Experience = 5 },
                new Employee { Id = 5, Name = "Eve", Department = "Marketing", Salary = 60000, Experience = 7 },
                new Employee { Id = 6, Name = "Frank", Department = "Finance", Salary = 45000, Experience = 3 },
                new Employee { Id = 7, Name = "Grace", Department = "HR", Salary = 51000, Experience = 6 },
                new Employee { Id = 8, Name = "Heidi", Department = "IT", Salary = 68000, Experience = 9 },
                new Employee { Id = 9, Name = "Ivan", Department = "Marketing", Salary = 47000, Experience = 2 },
                new Employee { Id = 10, Name = "Judy", Department = "Finance", Salary = 80000, Experience = 8 }
            };

            Console.WriteLine("===== Employee Management and Analytics System =====\n");

            // 1️⃣ Filter: Salary > 50,000
            var highSalary = employees.Where(e => e.Salary > 50000);
            Console.WriteLine("Employees with Salary > 50,000:");
            foreach (var e in highSalary)
                Console.WriteLine($"{e.Name,-10} | Dept: {e.Department,-10} | Salary: {e.Salary}");
            Console.WriteLine();

            // 2️⃣ Sort: By Experience (descending)
            var sortedByExperience = employees.OrderByDescending(e => e.Experience);
            Console.WriteLine("Employees Sorted by Experience (Descending):");
            foreach (var e in sortedByExperience)
                Console.WriteLine($"{e.Name,-10} | Experience: {e.Experience} years");
            Console.WriteLine();

            // 3️⃣ Group: By Department
            var groupByDept = employees.GroupBy(e => e.Department);
            Console.WriteLine("Employee Count by Department:");
            foreach (var grp in groupByDept)
                Console.WriteLine($"{grp.Key,-10} : {grp.Count()} employees");
            Console.WriteLine();

            // 4️⃣ Aggregate: Highest, Lowest, Average salary
            var highestSalary = employees.Max(e => e.Salary);
            var lowestSalary = employees.Min(e => e.Salary);
            var averageSalary = employees.Average(e => e.Salary);

            Console.WriteLine("Salary Analytics:");
            Console.WriteLine($"Highest Salary : {highestSalary}");
            Console.WriteLine($"Lowest Salary  : {lowestSalary}");
            Console.WriteLine($"Average Salary : {averageSalary:F2}");
            Console.WriteLine();

            // 5️⃣ Projection: Select Name and Department
            var nameDept = employees.Select(e => new { e.Name, e.Department });
            Console.WriteLine("Employee Names and Departments:");
            foreach (var e in nameDept)
                Console.WriteLine($"{e.Name,-10} | {e.Department}");
            Console.WriteLine();

            Console.WriteLine("===== End of Report =====");
            Console.ReadLine();
        }
    }
}
