using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System.IO;
using System.Linq;
using System.Windows; // WPF
using System.Windows.Controls; // WPF controls

namespace OperationsDashboardApp
{
    public partial class ShipmentUpdateDetailControl : System.Windows.Controls.UserControl
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private readonly Collection currentShipment;
        private readonly string _username;

        public ShipmentUpdateDetailControl(DbContextOptions<AppDbContext> options, Collection shipment, string username)
        {
            InitializeComponent();
            _options = options;
            currentShipment = shipment;
            _username = username;

            // Populate shipment details
            txtShipmentRef.Text = shipment.ShipmentReference;
            txtFileRef.Text = shipment.FileRef;
            txtWaybill.Text = shipment.WaybillNumber;
            cmbShipmentType.SelectedItem = cmbShipmentType.Items
                .Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == shipment.Service);
            txtLatestUpdate.Text = shipment.ShipmentUpdate;

            piecesGrid.ItemsSource = shipment.Pieces.ToList();

            // Restore document statuses
            RestoreDocStatus(lblMAWBStatus, btnClearMAWB, shipment.MAWBPath);
            RestoreDocStatus(lblHAWBStatus, btnClearHAWB, shipment.HAWBPath);
            RestoreDocStatus(lblDGDStatus, btnClearDGD, shipment.DGDPath);
            RestoreDocStatus(lblInvoiceStatus, btnClearInvoice, shipment.CommercialInvoicePath);
            RestoreDocStatus(lblCustomsStatus, btnClearCustoms, shipment.CustomsReleasePath);
            RestoreDocStatus(lblSADStatus, btnClearSAD, shipment.SADPath);
            RestoreDocStatus(lblOtherStatus, btnClearOther, shipment.OtherDocsPath);
        }

        private void RestoreDocStatus(System.Windows.Controls.TextBlock label, System.Windows.Controls.Button clearBtn, string path)
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                label.Text = Path.GetFileName(path);
                clearBtn.Visibility = Visibility.Visible;
            }
            else
            {
                label.Text = "No file uploaded";
                clearBtn.Visibility = Visibility.Collapsed;
            }
        }

        private string SaveUploadedFile(string sourcePath, string targetDir, string targetFileNameWithoutExt)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                return null;

            string ext = Path.GetExtension(sourcePath); // keep original extension
            string destPath = Path.Combine(targetDir, targetFileNameWithoutExt + ext);

            // Prevent copying onto itself
            if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
            {
                if (File.Exists(destPath))
                {
                    File.Delete(destPath); // overwrite cleanly
                }
                File.Copy(sourcePath, destPath, true);
            }

            return destPath;
        }



        // --- Document Handlers ---
        private void BrowseMAWB_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.MAWBPath = dlg.FileName;
                lblMAWBStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearMAWB.Visibility = Visibility.Visible;
            }
        }
        private void ClearMAWB_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.MAWBPath = null;
                lblMAWBStatus.Text = "No file uploaded";
                btnClearMAWB.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseHAWB_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.HAWBPath = dlg.FileName;
                lblHAWBStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearHAWB.Visibility = Visibility.Visible;
            }
        }
        private void ClearHAWB_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.HAWBPath = null;
                lblHAWBStatus.Text = "No file uploaded";
                btnClearHAWB.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseDGD_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.DGDPath = dlg.FileName;
                lblDGDStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearDGD.Visibility = Visibility.Visible;
            }
        }
        private void ClearDGD_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.DGDPath = null;
                lblDGDStatus.Text = "No file uploaded";
                btnClearDGD.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseInvoice_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.CommercialInvoicePath = dlg.FileName;
                lblInvoiceStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearInvoice.Visibility = Visibility.Visible;
            }
        }
        private void ClearInvoice_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.CommercialInvoicePath = null;
                lblInvoiceStatus.Text = "No file uploaded";
                btnClearInvoice.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseCustoms_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.CustomsReleasePath = dlg.FileName;
                lblCustomsStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearCustoms.Visibility = Visibility.Visible;
            }
        }
        private void ClearCustoms_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.CustomsReleasePath = null;
                lblCustomsStatus.Text = "No file uploaded";
                btnClearCustoms.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseSAD_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.SADPath = dlg.FileName;
                lblSADStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearSAD.Visibility = Visibility.Visible;
            }
        }
        private void ClearSAD_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.SADPath = null;
                lblSADStatus.Text = "No file uploaded";
                btnClearSAD.Visibility = Visibility.Collapsed;
            }
        }

        private void BrowseOther_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "All supported|*.pdf;*.docx;*.doc;*.xlsx;*.jpg;*.jpeg;*.png|PDF files|*.pdf|Word documents|*.docx;*.doc|Excel sheets|*.xlsx|Images|*.jpg;*.jpeg;*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                currentShipment.OtherDocsPath = dlg.FileName;
                lblOtherStatus.Text = Path.GetFileName(dlg.FileName);
                btnClearOther.Visibility = Visibility.Visible;
            }
        }
        private void ClearOther_Click(object sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("Are you sure you want to remove this file?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                currentShipment.OtherDocsPath = null;
                lblOtherStatus.Text = "No file uploaded";
                btnClearOther.Visibility = Visibility.Collapsed;
            }
        }

        // --- Save / Cancel ---
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext(_options))
            {
                var shipment = context.Collections.Include(s => s.Pieces).FirstOrDefault(s => s.Id == currentShipment.Id);
                if (shipment != null)
                {
                    shipment.FileRef = txtFileRef.Text;
                    shipment.WaybillNumber = txtWaybill.Text;
                    shipment.Service = (cmbShipmentType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();
                    shipment.ShipmentUpdate = txtLatestUpdate.Text;

                    var newPieces = piecesGrid.ItemsSource as System.Collections.Generic.List<CollectionPiece>;
                    if (newPieces != null)
                    {
                        shipment.Pieces.Clear();
                        foreach (var p in newPieces)
                        {
                            shipment.Pieces.Add(p);
                        }
                    }

                    string docsDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "wwwroot", "documents");
                    Directory.CreateDirectory(docsDir);

                    // ✅ Preserve original extension when saving
                    shipment.MAWBPath = SaveUploadedFile(currentShipment.MAWBPath, docsDir, $"Shipment_{shipment.Id}_MAWB");
                    shipment.HAWBPath = SaveUploadedFile(currentShipment.HAWBPath, docsDir, $"Shipment_{shipment.Id}_HAWB");
                    shipment.DGDPath = SaveUploadedFile(currentShipment.DGDPath, docsDir, $"Shipment_{shipment.Id}_DGD");
                    shipment.CommercialInvoicePath = SaveUploadedFile(currentShipment.CommercialInvoicePath, docsDir, $"Shipment_{shipment.Id}_Invoice");
                    shipment.CustomsReleasePath = SaveUploadedFile(currentShipment.CustomsReleasePath, docsDir, $"Shipment_{shipment.Id}_Customs");
                    shipment.SADPath = SaveUploadedFile(currentShipment.SADPath, docsDir, $"Shipment_{shipment.Id}_SAD");
                    shipment.OtherDocsPath = SaveUploadedFile(currentShipment.OtherDocsPath, docsDir, $"Shipment_{shipment.Id}_Other");

                    context.SaveChanges();

                    string outputPath = Path.Combine(docsDir, $"Shipment_{shipment.Id}.pdf");
                    ShipmentPdfGenerator.GenerateShipmentPdf(shipment, outputPath);
                }
            }

            System.Windows.MessageBox.Show("Shipment updated successfully.", "Save", MessageBoxButton.OK, MessageBoxImage.Information);

            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.contentPanel.Content = new ShipmentUpdatesControl(_options, _username);
            }
        }

        private void AddPiece_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var pieces = piecesGrid.ItemsSource as System.Collections.Generic.List<CollectionPiece>;
            if (pieces != null)
            {
                pieces.Add(new CollectionPiece { Length = 0, Width = 0, Height = 0, Weight = 0, Quantity = 1 });
                piecesGrid.ItemsSource = null;
                piecesGrid.ItemsSource = pieces;
            }
        }

        private void RemovePiece_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var piece = (sender as System.Windows.Controls.Button)?.DataContext as CollectionPiece;
            if (piece != null)
            {
                var pieces = piecesGrid.ItemsSource as System.Collections.Generic.List<CollectionPiece>;
                if (pieces != null)
                {
                    pieces.Remove(piece);
                    piecesGrid.ItemsSource = null;
                    piecesGrid.ItemsSource = pieces;
                }
            }
        }
        private void Cancel_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            txtFileRef.Text = currentShipment.FileRef;
            txtWaybill.Text = currentShipment.WaybillNumber;
            cmbShipmentType.SelectedItem = cmbShipmentType.Items
                .Cast<System.Windows.Controls.ComboBoxItem>()
                .FirstOrDefault(i => i.Content.ToString() == currentShipment.Service);
            txtLatestUpdate.Text = currentShipment.ShipmentUpdate;
            piecesGrid.ItemsSource = currentShipment.Pieces.ToList();

            RestoreDocStatus(lblMAWBStatus, btnClearMAWB, currentShipment.MAWBPath);
            RestoreDocStatus(lblHAWBStatus, btnClearHAWB, currentShipment.HAWBPath);
            RestoreDocStatus(lblDGDStatus, btnClearDGD, currentShipment.DGDPath);
            RestoreDocStatus(lblInvoiceStatus, btnClearInvoice, currentShipment.CommercialInvoicePath);
            RestoreDocStatus(lblCustomsStatus, btnClearCustoms, currentShipment.CustomsReleasePath);
            RestoreDocStatus(lblSADStatus, btnClearSAD, currentShipment.SADPath);
            RestoreDocStatus(lblOtherStatus, btnClearOther, currentShipment.OtherDocsPath);

            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.contentPanel.Content = new ShipmentUpdatesControl(_options, _username);
            }
        }

    }
}