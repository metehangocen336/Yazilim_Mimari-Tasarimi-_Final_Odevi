namespace KampusDuyuruSistemi.Domain
{
    public class EventAnnouncement : Announcement
    {
        public EventAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
            Type = "event";
            CreatedAt = DateTime.Now;
        }
    }
}