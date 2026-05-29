using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class SmsNotification : INotification
    {
        public void Send(string userName, Announcement announcement)
        {
            Logger.Instance.Log($"[SMS] {userName} → {announcement.Title}");
            Console.WriteLine($"[SMS] {userName} adlı kullanıcıya SMS gönderildi: {announcement.Title}");
        }
    }
}