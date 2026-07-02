using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Diagnostics; // for Debug.WriteLine

namespace OperationsPortal.Services
{
    public class QuotePdfService
    {
        public void GenerateTestPdf(string filePath)
        {
            Debug.WriteLine($"GenerateTestPdf called with path: {filePath}");

            using (var writer = new PdfWriter(filePath))
            using (var pdf = new PdfDocument(writer))
            {
                var doc = new Document(pdf);
                doc.Add(new Paragraph("HELLO WORLD PDF TEST"));
            }

            Debug.WriteLine($"PDF successfully written to: {filePath}");
        }
    }
}
