//using System;

//sealed class EmployeePayroll
//{
//    public double CalculateSalary(double basic)
//    {
//        return basic;
//    }

//    public double CalculateTax(double salary)
//    {
//        return salary * 0.10;
//    }

//    public double CalculateNetSalary(double salary, double tax)
//    {
//        return salary - tax;
//    }

//    static void Main()
//    {
//        EmployeePayroll emp = new EmployeePayroll();

//        double salary = emp.CalculateSalary(50000);
//        double tax = emp.CalculateTax(salary);
//        double net = emp.CalculateNetSalary(salary, tax);

//        Console.WriteLine("Salary: " + salary);
//        Console.WriteLine("Tax: " + tax);
//        Console.WriteLine("Net Salary: " + net);
//    }
//}