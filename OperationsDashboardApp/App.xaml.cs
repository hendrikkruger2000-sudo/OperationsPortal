using Microsoft.EntityFrameworkCore;
using System.Windows; // only WPF

namespace OperationsDashboardApp
{
    // Explicitly inherit WPF Application
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(@"Data Source=C:\Users\Hendrik\Documents\Operations Portal\OperationsPortal\OperationsPortal\operations.db")
            .Options;
            var loginWindow = new LoginWindow(options);
            loginWindow.Show();
        }
    }
}
