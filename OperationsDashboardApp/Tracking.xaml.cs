using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;

namespace OperationsPortal.Views
{
    public partial class Tracking : System.Windows.Controls.UserControl
    {
        public Tracking()
        {
            InitializeComponent();
            this.Loaded += Tracking_Loaded;
        }

        private async void Tracking_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await TrackTraceWebView.EnsureCoreWebView2Async();

            // Handle new window requests inline
            TrackTraceWebView.CoreWebView2.NewWindowRequested += (s, args) =>
            {
                args.Handled = true;
                TrackTraceWebView.CoreWebView2.Navigate(args.Uri);
            };

            // Navigate directly to Track-Trace
            TrackTraceWebView.CoreWebView2.Navigate("https://www.track-trace.com/");
        }

        private void BtnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (TrackTraceWebView.CoreWebView2.CanGoBack)
            {
                TrackTraceWebView.CoreWebView2.GoBack();
            }
        }

        private void BtnRefresh_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            TrackTraceWebView.CoreWebView2.Reload();
        }
    }
}
