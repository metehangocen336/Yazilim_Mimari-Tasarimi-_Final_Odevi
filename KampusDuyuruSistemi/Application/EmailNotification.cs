using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class EmailNotification : INotification
    {
        public void Send(string userName, Announcement announcement)
        {
            Logger.Instance.Log($"[EMAIL] {userName} → {announcement.Title}");
            Console.WriteLine($"[EMAIL] {userName} adlı kullanıcıya email gönderildi: {announcement.Title}");
        }
    }
}