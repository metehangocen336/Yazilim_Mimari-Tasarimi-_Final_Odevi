namespace KampusDuyuruSistemi.Domain
{
    public class Student : User, IObserver
    {
        private readonly string _notificationChannel;

        public Student(string name, string email, string notificationChannel = "email")
        {
            Name = name;
            Email = email;
            Role = "student";
            _notificationChannel = notificationChannel;
        }

        public string NotificationChannel => _notificationChannel;

        public void Update(Announcement announcement)
        {
            Console.WriteLine($"[ÖĞRENCİ BİLDİRİMİ] {Name} → {announcement.Title}");
        }
    }
}