using System;
namespace NotificationServiceBase
{
    public class EmailNotificationService : NotificationServiceBase
    {
        public override void Send(string to, string message)
        {
            if (!Validate(to))
            {
                Log ($"Invalid email address: {to}");
                return;
            }
            string formatted = FormatMessage(message);
            Console.WriteLine($"Sending EMAIL to {to}: {formatted}");
        }

        public override bool Validate(string to)
        {
            return to.Contains("@") && to.Contains(".");
        }
    }
}
