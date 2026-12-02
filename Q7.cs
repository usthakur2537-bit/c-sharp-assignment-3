//using System;
//using System.Collections.Generic;

//class Repository<T>
//{
//    private List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public T Get(int index)
//    {
//        return items[index];
//    }
//}

//class Student
//{
//    public string Name { get; set; }
//}

//class Employee
//{
//    public string Name { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        Repository<Student> students = new Repository<Student>();

//        students.Add(new Student { Name = "Utkarsh" });

//        Repository<Employee> employees = new Repository<Employee>();

//        employees.Add(new Employee { Name = "Rahul" });

//        Console.WriteLine("Student: " + students.Get(0).Name);
//        Console.WriteLine("Employee: " + employees.Get(0).Name);
//    }
//}