using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System.Linq;
using System.Windows;

namespace OperationsDashboardApp
{
    public partial class LoginWindow : Window
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public LoginWindow(DbContextOptions<AppDbContext> options)
        {
            InitializeComponent();
            _options = options;
        }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            using (var context = new AppDbContext(_options))
            {
                var user = context.OpsUsers.FirstOrDefault(u => u.Username == username);

                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    var mainWindow = new MainWindow(_options, user.Username);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    System.Windows.MessageBox.Show("Invalid username or password.",
                        "Login Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
