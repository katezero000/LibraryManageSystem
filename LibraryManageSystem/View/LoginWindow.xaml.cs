using System.Linq;
using System.Windows;
using LibraryManageSystem.Service;

namespace LibraryManageSystem.View
{
    public partial class LoginWindow : Window
    {
        private readonly ILibraryService _libraryService;

        public LoginWindow(ILibraryService libraryService)
        {
            InitializeComponent();
            _libraryService = libraryService;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            var user = _libraryService.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

            if (user != null)
            {
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}