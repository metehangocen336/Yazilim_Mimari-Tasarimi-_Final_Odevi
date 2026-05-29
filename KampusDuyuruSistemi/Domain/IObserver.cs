namespace KampusDuyuruSistemi.Domain
{
    public interface IObserver
    {
        void Update(Announcement announcement);
    }
}