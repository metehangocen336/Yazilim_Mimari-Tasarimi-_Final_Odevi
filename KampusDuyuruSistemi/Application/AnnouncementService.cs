using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class AnnouncementService
    {
        private readonly AnnouncementPublisher _publisher;

        public AnnouncementService(AnnouncementPublisher publisher)
        {
            _publisher = publisher;
        }

        public Announcement CreateAndPublish(string type, string title, string content, string targetRole = "all", string notificationChannel = "email")
        {
            var settings = ApplicationSettings.Instance;

            Logger.Instance.Log($"[{settings.AppName}] Yeni duyuru işlemi başladı.");

            var announcement = AnnouncementFactory.Create(type, title, content);
            announcement.TargetRole = targetRole;
            announcement.NotificationChannel = notificationChannel;

            _publisher.PublishToRole(announcement, targetRole, notificationChannel);

            Logger.Instance.Log($"[{settings.AppName}] Duyuru başarıyla yayınlandı. Kanal: {notificationChannel}");

            return announcement;
        }

        public void AddObserver(IObserver observer)
        {
            _publisher.Subscribe(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            _publisher.Unsubscribe(observer);
        }
    }
}