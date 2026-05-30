using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class AnnouncementPublisher
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Yeni observer kayıt edildi.");
        }

        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Observer sistemden çıkarıldı.");
        }

        public void Publish(Announcement announcement)
        {
            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Duyuru yayınlanıyor: {announcement.Title}");

            foreach (var observer in _observers)
                observer.Update(announcement);

            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] {_observers.Count} kullanıcıya bildirim gönderildi.");
        }
        public void PublishToRole(Announcement announcement, string targetRole, string notificationChannel)
        {
            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Duyuru yayınlanıyor: {announcement.Title} → Hedef: {targetRole} → Kanal: {notificationChannel}");

            var targets = _observers.Where(o =>
            {
                if (targetRole == "all") return true;
                if (targetRole == "student" && o is Student) return true;
                if (targetRole == "teacher" && o is Teacher) return true;
                return false;
            }).ToList();

            foreach (var observer in targets)
            {
                observer.Update(announcement);
                var notification = NotificationFactory.Create(notificationChannel);
                notification.Send(((User)observer).Name, announcement);
            }

            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] {targets.Count} kullanıcıya {notificationChannel.ToUpper()} bildirimi gönderildi.");
        }

        public int ObserverCount => _observers.Count;
    }
}