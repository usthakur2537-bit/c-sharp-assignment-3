using System;

abstract class Notification
{
    public abstract void SendNotification();
}

class EmailNotification : Notification
{
    public override void SendNotification()
    {
        Console.WriteLine("Email notification sent.");
    }
}

sealed class ImportantEmailNotification : EmailNotification
{
    public void SendImportantNotification()
    {
        Console.WriteLine("Important email notification sent.");
    }
}

class Program
{
    static void Main()
    {
        EmailNotification email = new EmailNotification();
        email.SendNotification();

        ImportantEmailNotification important =
            new ImportantEmailNotification();

        important.SendImportantNotification();
    }
}
