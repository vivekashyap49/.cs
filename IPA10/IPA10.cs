using System;

namespace IPA10
{
    public class Solution
    {
        public static void Main(string[] args)
        {
            Employee[] employees = new Employee[4];
            for (int i = 0; i < employees.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string name = Console.ReadLine();
                string branch = Console.ReadLine();
                double rating = double.Parse(Console.ReadLine());
                bool transport = bool.Parse(Console.ReadLine());
                employees[i] = new Employee(id, name, branch, rating, transport);
            }

            string branchName = Console.ReadLine();

            int count = findCountOfEmployeesUsingCompTransport(employees, branchName);
            Console.WriteLine(count > 0 ? count.ToString() : "No such Employees");

            Employee second = findEmployeeWithSecondHighestRating(employees);
            if (second != null)
            {
                Console.WriteLine(second.EmployeeId);
                Console.WriteLine(second.Name);
            }
            else
            {
                Console.WriteLine("All Employees using company transport");
            }
        }

        public static int findCountOfEmployeesUsingCompTransport(Employee[] employees, string branch)
        {
            int count = 0;
            foreach (Employee employee in employees)
            {
                if (employee.Branch == branch && employee.CompanyTransport)
                    count++;
            }
            return count;
        }

        public static Employee findEmployeeWithSecondHighestRating(Employee[] employees)
        {
            Employee highest = null;
            Employee secondHighest = null;

            foreach (Employee employee in employees)
            {
                if (!employee.CompanyTransport)
                {
                    if (highest == null || employee.Rating > highest.Rating)
                    {
                        secondHighest = highest;
                        highest = employee;
                    }
                    else if (secondHighest == null || employee.Rating > secondHighest.Rating)
                    {
                        secondHighest = employee;
                    }
                }
            }
            return secondHighest;
        }
    }

    public class Employee
    {
        private int employeeId;
        private string name;
        private string branch;
        private double rating;
        private bool companyTransport;

        public Employee(int employeeId, string name, string branch, double rating, bool companyTransport)
        {
            this.employeeId = employeeId;
            this.name = name;
            this.branch = branch;
            this.rating = rating;
            this.companyTransport = companyTransport;
        }

        public int EmployeeId { get { return employeeId; } set { employeeId = value; } }
        public string Name { get { return name; } set { name = value; } }
        public string Branch { get { return branch; } set { branch = value; } }
        public double Rating { get { return rating; } set { rating = value; } }
        public bool CompanyTransport { get { return companyTransport; } set { companyTransport = value; } }
    }
}
