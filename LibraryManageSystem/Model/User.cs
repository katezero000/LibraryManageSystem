using Prism.Mvvm;

namespace LibraryManageSystem.Model
{
    public class User : BindableBase
    {
        private string _username;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private string _passwordHash;
        public string PasswordHash
        {
            get => _passwordHash;
            set => SetProperty(ref _passwordHash, value);
        }

        private string _role; // "Admin", "Librarian"
        public string Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }
    }
}