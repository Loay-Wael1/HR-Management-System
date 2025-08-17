using System;

namespace HR_Management_System
{
    class Program
    {
        static void Main(string[] args)
        {
            HR_System hr = new HR_System();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n========== HR Management System ==========");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Delete Employee");
                Console.WriteLine("3. Edit Employee");
                Console.WriteLine("4. Find Employee by ID");
                Console.WriteLine("5. Show All Employees");
                Console.WriteLine("6. Calculate Total Payroll");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddEmployeeMenu(hr);
                        break;

                    case "2":
                        Console.Write("Enter Employee ID to delete: ");
                        int delId = int.Parse(Console.ReadLine());
                        hr.delEmpolyee(delId);
                        break;

                    case "3":
                        Console.Write("Enter Employee ID to edit: ");
                        int editId = int.Parse(Console.ReadLine());

                        Console.Write("Enter new phone: ");
                        string newPhone = Console.ReadLine();

                        Console.Write("Enter new job title: ");
                        string newJob = Console.ReadLine();

                        hr.editEmployee(editId, newPhone, newJob);
                        break;

                    case "4":
                        Console.Write("Enter Employee ID to find: ");
                        int findId = int.Parse(Console.ReadLine());
                        hr.findEmployee(findId);
                        break;

                    case "5":
                        hr.ShowAll();
                        break;

                    case "6":
                        hr.calcTotalPayroll();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void AddEmployeeMenu(HR_System hr)
        {
            Console.WriteLine("Select Employee Type:");
            Console.WriteLine("1. Hourly Employee");
            Console.WriteLine("2. Salaried Employee");
            Console.WriteLine("3. Manager");
            Console.WriteLine("4. Commission Employee");
            Console.Write("Your choice: ");
            string type = Console.ReadLine();

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Job Title: ");
            string job = Console.ReadLine();

            Employee emp = null;

            switch (type)
            {
                case "1":
                    Console.Write("Hours Worked: ");
                    double hours = double.Parse(Console.ReadLine());

                    Console.Write("Hourly Rate: ");
                    double rate1 = double.Parse(Console.ReadLine());

                    emp = new HourlyEmployee(name, id, phone, email, job, hours, rate1);
                    break;

                case "2":
                    Console.Write("Salary: ");
                    double salary = double.Parse(Console.ReadLine());

                    emp = new SalariedEmployee(name, salary, id, phone, email, job);
                    break;

                case "3":
                    Console.Write("Salary: ");
                    double sal = double.Parse(Console.ReadLine());

                    Console.Write("Bonus: ");
                    double bonus = double.Parse(Console.ReadLine());

                    emp = new ManagerEmployee(name, sal, id, phone, email, job, bonus);
                    break;

                case "4":
                    Console.Write("Target: ");
                    double target = double.Parse(Console.ReadLine());

                    Console.Write("Commission Rate: ");
                    double rate2 = double.Parse(Console.ReadLine());

                    emp = new CommissionEmployee(name, id, phone, email, job, target, rate2);
                    break;

                default:
                    Console.WriteLine("Invalid employee type.");
                    return;
            }

            Console.WriteLine("Do you want to add a Health Benefit? (y/n)");
            if (Console.ReadLine().ToLower() == "y")
            {
                Console.Write("Enter Plan Type: ");
                string planType = Console.ReadLine();

                Console.Write("Enter Amount: ");
                double amount = double.Parse(Console.ReadLine());

                Console.Write("Enter Coverage: ");
                string coverage = Console.ReadLine();

                Console.Write("Enter Info: ");
                string info = Console.ReadLine();

                emp.AddBenefit(new HealthBenefit(info, coverage, planType, amount));
            }

            hr.addEmpolyee(emp);
            Console.WriteLine("Employee added successfully.");
        }
    }
}
