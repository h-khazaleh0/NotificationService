using System;

namespace NotificationServiceBase
{
    //نظام الاشعارات هو نظام يتيح لنا ارسال اشعارات الى المستخدمين عبر وسائل مختلفة مثل الايميل او الرسائل النصية.
    public interface INotificationService
    {
        void Send (string to , string message);//مثود ارسال اشعار الى شخص معين و يأخذ رقم الهاتف او الايميل و الرسالة

        bool Validate(string to); //مثود للتحقق من صحة رقم الهاتف او الايميل قبل ارسال الاشعار

        string FormatMessage(string message); //مثود لتنسيق الرسالة قبل ارسالها
    }
}

