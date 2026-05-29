namespace KampusDuyuruSistemi.Domain
{
    public class ExamAnnouncement : Announcement
    {
        public ExamAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
            Type = "exam";
            CreatedAt = DateTime.Now;
        }
    }
}