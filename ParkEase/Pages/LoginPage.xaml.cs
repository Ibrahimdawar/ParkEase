using ParkEase.Database;
using ParkEase.Models;

namespace ParkEase.Pages
{
    public partial class LoginPage : ContentPage
    {
        private readonly DatabaseService _database;

        public LoginPage(DatabaseService database)
        {
            InitializeComponent();
            _database = database;
            CreateDefaultAdmin();
        }

        // Creates a default admin if no users exist
        private async void CreateDefaultAdmin()
        {
            var user = await _database.GetUserAsync("admin", "admin123");
            if (user == null)
            {
                await _database.SaveUserAsync(new User
                {
                    Username = "admin",
                    Password = "admin123",
                    Role = "Admin"
                });
            }
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            // Validation
            if (string.IsNullOrEmpty(username) || 
                string.IsNullOrEmpty(password))
            {
                ErrorLabel.Text = "Please enter username and password!";
                return;
            }

            // Check user in database
            var user = await _database.GetUserAsync(username, password);

            if (user != null)
            {
                // Login successful — go to Dashboard
                await Shell.Current.GoToAsync("//DashboardPage");
            }
            else
            {
                ErrorLabel.Text = "Invalid username or password!";
            }
        }
    }
}