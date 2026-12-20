using System;

namespace IPA52
{
    public class Solution
    {
        public static void Main(string[] args)
        {
            Employee[] employees = new Employee[5];
            for (int i = 0; i < employees.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string name = Console.ReadLine();
                string dept = Console.ReadLine();
                int rating = int.Parse(Console.ReadLine());
                int salary = int.Parse(Console.ReadLine());
                employees[i] = new Employee(id, name, dept, rating, salary);
            }

            int salaryInput = int.Parse(Console.ReadLine());
            string deptInput = Console.ReadLine();

            string[] departments = findDept(employees, salaryInput);
            if (departments != null)
                Console.WriteLine(string.Join(", ", departments));
            else
                Console.WriteLine("No Department found");

            int secondHighest = findSecondHighestSalary(employees, deptInput);
            Console.WriteLine(secondHighest != 0 ? secondHighest.ToString() : "No data found");
        }

        public static string[] findDept(Employee[] employees, int salary)
        {
            string[] departments = new string[0];
            for (int i = 0; i < employees.Length; i++)
            {
                if (employees[i].Salary == salary && employees[i].Rating >= 3)
                {
                    Array.Resize(ref departments, departments.Length + 1);
                    departments[departments.Length - 1] = employees[i].Dept;
                }
            }
            return departments.Length > 0 ? departments : null;
        }

        public static int findSecondHighestSalary(Employee[] employees, string dept)
        {
            int highest = int.MinValue;
            int secondHighest = int.MinValue;

            foreach (Employee employee in employees)
            {
                if (string.Equals(employee.Dept, dept, StringComparison.OrdinalIgnoreCase))
                {
                    if (employee.Salary > highest)
                    {
                        secondHighest = highest;
                        highest = employee.Salary;
                    }
                    else if (employee.Salary > secondHighest)
                    {
                        secondHighest = employee.Salary;
                    }
                }
            }

            return secondHighest == int.MinValue ? 0 : secondHighest;
        }
    }

    public class Employee
    {
        private int empId;
        private string empName;
        private string dept;
        private int rating;
        private int salary;

        public Employee(int empId, string empName, string dept, int rating, int salary)
        {
            this.empId = empId;
            this.empName = empName;
            this.dept = dept;
            this.rating = rating;
            this.salary = salary;
        }

        public int EmpId { get { return empId; } set { empId = value; } }
        public string EmpName { get { return empName; } set { empName = value; } }
        public string Dept { get { return dept; } set { dept = value; } }
        public int Rating { get { return rating; } set { rating = value; } }
        public int Salary { get { return salary; } set { salary = value; } }
    }
}
