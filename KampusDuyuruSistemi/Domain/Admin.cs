namespace KampusDuyuruSistemi.Domain
{
    public class Admin : User
    {
        public Admin(string name, string email)
        {
            Name = name;
            Email = email;
            Role = "admin";
        }
    }
}