using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;

namespace OperationsPortal.Views
{
    public partial class Invoicing : System.Windows.Controls.UserControl
    {
        public Invoicing()
        {
            InitializeComponent();
            this.Loaded += Invoicing_Loaded;
        }

        private async void Invoicing_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await XeroWebView.EnsureCoreWebView2Async();

            // Keep navigation inline
            XeroWebView.CoreWebView2.NewWindowRequested += (s, args) =>
            {
                args.Handled = true;
                XeroWebView.CoreWebView2.Navigate(args.Uri);
            };

            // Navigate directly to Xero login/invoicing
            XeroWebView.CoreWebView2.Navigate("https://login.xero.com/");
        }

        private void BtnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (XeroWebView.CoreWebView2.CanGoBack)
            {
                XeroWebView.CoreWebView2.GoBack();
            }
        }

        private void BtnRefresh_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            XeroWebView.CoreWebView2.Reload();
        }
    }
}
