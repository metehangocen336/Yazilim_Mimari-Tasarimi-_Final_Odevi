namespace KampusDuyuruSistemi.Domain
{
    public class FoodMenuAnnouncement : Announcement
    {
        public FoodMenuAnnouncement(string title, string content)
        {
            Title = title;
            Content = content;
            Type = "food";
            CreatedAt = DateTime.Now;
        }
    }
}