namespace KampusDuyuruSistemi.Domain
{
    public class Teacher : User, IObserver
    {
        private readonly string _notificationChannel;

        public Teacher(string name, string email, string notificationChannel = "sms")
        {
            Name = name;
            Email = email;
            Role = "teacher";
            _notificationChannel = notificationChannel;
        }

        public string NotificationChannel => _notificationChannel;

        public void Update(Announcement announcement)
        {
            Console.WriteLine($"[ÖĞRETMEN BİLDİRİMİ] {Name} → {announcement.Title}");
        }
    }
}