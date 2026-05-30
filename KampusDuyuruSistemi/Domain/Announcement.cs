namespace KampusDuyuruSistemi.Domain
{
    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string TargetRole { get; set; } = "all";
        public string NotificationChannel { get; set; } = "email";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}