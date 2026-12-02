
//using System;

//sealed class AppConfiguration
//{
//    private static AppConfiguration instance =
//        new AppConfiguration();

//    public string ConnectionString =
//        "Server=localhost;Database=CollegeDB";

//    public string ApplicationName = "Student Management System";

//    private AppConfiguration()
//    {
//    }

//    public static AppConfiguration GetInstance()
//    {
//        return instance;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        AppConfiguration config =
//            AppConfiguration.GetInstance();

//        Console.WriteLine("Application: "
//            + config.ApplicationName);

//        Console.WriteLine("Connection: "
//            + config.ConnectionString);
//    }
//}