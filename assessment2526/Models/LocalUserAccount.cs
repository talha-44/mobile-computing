using assessment2526.Models;

namespace assessment2526.Models
{
    public class LocalUserAccount
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public UserProfile Profile { get; set; } = new UserProfile();
    }
}