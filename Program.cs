using NotificationServiceBase;
using System;


EmailNotificationService emailService = new EmailNotificationService();
emailService.Send("hamza@gmail.com", "Hello email");//رح يتم ارسال الايميل بنجاح
emailService.Send("hamzagmail.com", "Hello email");//رح يتم تسجيل رسالة خطأ في اللوج بسبب عدم صحة الايميل


SmsNotificationService smsService = new SmsNotificationService();
smsService.Send("0788888888", "Hello sms");//رح يتم ارسال الرسالة بنجاح
smsService.Send("078858888", "Hello sms");//رح يتم تسجيل رسالة خطأ في اللوج بسبب عدم صحة رقم الهاتف












