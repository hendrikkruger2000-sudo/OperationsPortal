using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using OperationsPortal.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OperationsDashboardApp
{
    public partial class MainWindow : Window
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private readonly string _username;

        public MainWindow(DbContextOptions<AppDbContext> options, string username)
        {
            InitializeComponent();
            _options = options;
            _username = username;
            lblHeader.Content = $"Welcome, {_username}";
        }

        private void btnSignOut_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow(_options);
            loginWindow.Show();
            this.Close();
        }

        private void btnCollections_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new CollectionsControl(_options);
        }

        private void btnActiveShipments_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new ActiveShipmentsControl(_options, _username);
        }

        private void btnUpdates_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new ShipmentUpdatesControl(_options, _username);
        }

        private void btnJobBook_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new JobBookControl(_options);
        }


        private void btnFiles_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new FilesControl(_options);
        }

        private void btnTracking_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new Tracking();
        }
        private void btnInvoicing_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new Invoicing();
        }
        private void btnQuoteRequest_Click(object sender, RoutedEventArgs e)
        {
            contentPanel.Content = new QuoteRequests(_options);
        }
    }
}
