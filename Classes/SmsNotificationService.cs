using System;

namespace NotificationServiceBase
{
    public class SmsNotificationService : NotificationServiceBase
    {
        public override void Send(string to, string message)
        {
            if (!Validate(to))
            {
                Log($"Invalid phone numper: {to}");
                return;
            }
            string formatted = FormatMessage(message);
            Console.WriteLine($"Sending SMS to {to}: {formatted}");
        }

        public override bool Validate(string to)
        {
            return to.Length==10;
        }
    }
}
