using System;
using NotificationServiceBase;

namespace NotificationServiceBase
{
    public abstract class NotificationServiceBase : INotificationService
    {
        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}\n");
        }
        public virtual string FormatMessage(string message)
        {
            return $"** {message} **";
        }
        public abstract void Send(string to, string message);
        public abstract bool Validate(string to);
    }
}
