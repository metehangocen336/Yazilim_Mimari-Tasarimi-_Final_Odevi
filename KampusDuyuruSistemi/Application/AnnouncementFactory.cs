using KampusDuyuruSistemi.Domain;

namespace KampusDuyuruSistemi.Application
{
    public class AnnouncementFactory
    {
        public static Announcement Create(string type, string title, string content)
        {
            Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] Factory: '{type}' türünde duyuru oluşturuluyor.");

            return type.ToLower() switch
            {
                "exam"    => new ExamAnnouncement(title, content),
                "event"   => new EventAnnouncement(title, content),
                "food"    => new FoodMenuAnnouncement(title, content),
                "library" => new LibraryAnnouncement(title, content),
                _         => throw new ArgumentException($"Bilinmeyen duyuru türü: {type}")
            };
        }
    }
}