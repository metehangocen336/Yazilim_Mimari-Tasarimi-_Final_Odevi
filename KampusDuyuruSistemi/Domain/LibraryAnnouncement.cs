namespace KampusDuyuruSistemi.Domain
{
    public class LibraryAnnouncement : Announcement
    {
        public LibraryAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
            Type = "library";
            CreatedAt = DateTime.Now;
        }
    }
}