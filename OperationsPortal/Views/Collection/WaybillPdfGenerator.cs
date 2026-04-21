using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;
using ZXing;
using ZXing.Common;

namespace OperationsPortal.Models
{
    public static class WaybillPdfGenerator
    {
        public static void Generate(Collection collection, string path)
        {
            // Generate barcode
            var barcodeWriter = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions { Height = 80, Width = 300, Margin = 2 }
            };
            var pixelData = barcodeWriter.Write(collection.ShipmentReference);

            using var image = new Image<Rgba32>(pixelData.Width, pixelData.Height);
            image.ProcessPixelRows(accessor =>
            {
                for (int y = 0; y < pixelData.Height; y++)
                {
                    var row = accessor.GetRowSpan(y);
                    for (int x = 0; x < pixelData.Width; x++)
                    {
                        int offset = (y * pixelData.Width + x) * 4;
                        row[x] = new Rgba32(
                            pixelData.Pixels[offset],
                            pixelData.Pixels[offset + 1],
                            pixelData.Pixels[offset + 2],
                            pixelData.Pixels[offset + 3]);
                    }
                }
            });

            using var ms = new MemoryStream();
            image.SaveAsPng(ms);
            ms.Position = 0;

            // Build PDF
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Header().Row(row =>
                    {
                        row.RelativeColumn().Text($"Waybill {collection.ShipmentReference}")
                        .FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().Text("Shipment Information").Bold().FontSize(16);
                        col.Item().Text($"Shipment Type: {collection.ShipmentType}");
                        col.Item().Text($"IncoTerm: {collection.IncoTerm}");
                        col.Item().Text($"Notes: {collection.ShipperNotes}");

                        col.Item().PaddingVertical(10).Background(Colors.Grey.Lighten3).Column(c =>
                        {
                            c.Item().Text("Collection Details").Bold().FontSize(16);
                            c.Item().Text($"Company: {collection.CollectionCompanyName}");
                            c.Item().Text($"Contact: {collection.CollectionContactName}");
                            c.Item().Text($"Number: {collection.CollectionContactNumber}");
                            c.Item().Text($"Email: {collection.CollectionEmails}");
                            c.Item().Text($"Address: {collection.CollectionStreet} {collection.CollectionStreetNumber}, {collection.CollectionCity}");
                        });

                        col.Item().PaddingVertical(10).Background(Colors.Grey.Lighten3).Column(c =>
                        {
                            c.Item().Text("Delivery Details").Bold().FontSize(16);
                            c.Item().Text($"Company: {collection.DeliveryCompanyName}");
                            c.Item().Text($"Contact: {collection.DeliveryContactName}");
                            c.Item().Text($"Number: {collection.DeliveryContactNumber}");
                            c.Item().Text($"Email: {collection.DeliveryEmails}");
                            c.Item().Text($"Address: {collection.DeliveryStreet} {collection.DeliveryStreetNumber}, {collection.DeliveryCity}");
                        });
                        // Pieces section
                        col.Item().Text("Pieces").Bold().FontSize(16);

                        int totalQuantity = 0;
                        foreach (var piece in collection.Pieces)
                        {
                            col.Item().Text(
                                $"Weight: {piece.Weight} kg | " +
                                $"Dims: {piece.Length} x {piece.Width} x {piece.Height} cm | " +
                                $"Quantity: {piece.Quantity}"
                            );
                            totalQuantity += piece.Quantity;
                        }

                        // Total quantity line
                        col.Item().Text($"Total Quantity: {totalQuantity}").Bold();

                        col.Item().PaddingTop(20).AlignCenter().Image(ms.ToArray());
                    });

                    page.Footer().AlignRight().Text($"Generated on {DateTime.Now}");
                });
            }).GeneratePdf(path);
        }
    }
}