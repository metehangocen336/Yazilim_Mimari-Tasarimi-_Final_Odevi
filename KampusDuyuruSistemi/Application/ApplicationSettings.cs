namespace KampusDuyuruSistemi.Application
{
    public class ApplicationSettings
    {
        private static ApplicationSettings? _instance;
        private static readonly object _lock = new object();

        private ApplicationSettings() { }

        public static ApplicationSettings Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new ApplicationSettings();
                    }
                }
                return _instance;
            }
        }

        public string AppName { get; } = "Kampüs Duyuru Sistemi";
        public string University { get; } = "Bakırçay Üniversitesi";
        public string Version { get; } = "1.0.0";
        public bool EmailEnabled { get; } = true;
        public bool SmsEnabled { get; } = true;
        public int MaxNotificationCount { get; } = 100;
    }
}