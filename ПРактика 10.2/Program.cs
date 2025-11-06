using System;

namespace Employee
{
    public class Employee
    {
        private string name;
        private double salary;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value < 0 || value > 1_000_000)
                    throw new ArgumentException("Зарплата не может быть отрицательной");
                salary = value;
            }
        }
        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public Employee(string name) : this(name, 50000)
        {
        }
        public void Work()
        {
            Console.WriteLine($"{name} работает его зарплата: {salary}.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Employee employee1 = new Employee("Ваня", 80000);
            Employee employee2 = new Employee("Саша");
            employee1.Work();
            employee2.Work();
            try
            {
                Employee invalidEmployee = new Employee("зарплата отрицательна", -1000);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
