using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class NotificationFactory
    {
        public static INotification Create(string channel)
        {
            var settings = ApplicationSettings.Instance;

            Logger.Instance.Log($"[{settings.AppName}] NotificationFactory: '{channel}' kanalı oluşturuluyor.");

            return channel.ToLower() switch
            {
                "email" when settings.EmailEnabled => new EmailNotification(),
                "sms"   when settings.SmsEnabled   => new SmsNotification(),
                "email" => throw new InvalidOperationException("Email bildirimi kapalı."),
                "sms"   => throw new InvalidOperationException("SMS bildirimi kapalı."),
                _       => throw new ArgumentException($"Bilinmeyen bildirim kanalı: {channel}")
            };
        }
    }
}