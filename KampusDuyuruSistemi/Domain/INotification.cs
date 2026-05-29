namespace KampusDuyuruSistemi.Domain
{
    public interface INotification
    {
        void Send(string userName, Announcement announcement);
    }
}