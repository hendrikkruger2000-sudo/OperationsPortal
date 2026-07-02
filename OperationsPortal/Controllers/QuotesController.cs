using Microsoft.AspNetCore.Mvc;
using OperationsPortal.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class QuotesController : Controller
{
    private readonly AppDbContext _context;

    public QuotesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult RequestQuote()
    {
        return View();
    }

    [HttpPost("accept")]
    public IActionResult AcceptQuote([FromForm] int quoteId)
    {
        var quote = _context.Quotes.Find(quoteId);
        if (quote == null) return NotFound();

        quote.Status = "Accepted";
        _context.SaveChanges();

        _context.Collections.Add(new Collection
        {
            QuoteId = quote.Id,
            CreatedAt = DateTime.Now,
            Status = "Pending"
        });
        _context.SaveChanges();

        return Ok(new { message = "Quote accepted and pushed to collections." });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Quote quote, IFormFile? msdsFile, IFormFile? commercialInvoiceFile)
    {
        if (ModelState.IsValid)
        {
            // 🔹 Generate next quote number
            int nextId = (_context.Quotes.Any()) ? _context.Quotes.Max(q => q.Id) + 1 : 1;
            quote.QuoteNumber = $"QUO{nextId:D4}";

            // 🔹 Attach parent Quote to each Piece
            if (quote.Pieces != null)
            {
                foreach (var piece in quote.Pieces)
                {
                    piece.Quote = quote;
                }
            }

            // 🔹 Save uploaded files
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            if (msdsFile != null && msdsFile.Length > 0)
            {
                var msdsPath = Path.Combine(uploadsDir, $"MSDS_{quote.QuoteNumber}_{msdsFile.FileName}");
                using (var stream = new FileStream(msdsPath, FileMode.Create))
                {
                    msdsFile.CopyTo(stream);
                }
                quote.MSDSPath = "/uploads/" + Path.GetFileName(msdsPath);
            }

            if (commercialInvoiceFile != null && commercialInvoiceFile.Length > 0)
            {
                var invoicePath = Path.Combine(uploadsDir, $"Invoice_{quote.QuoteNumber}_{commercialInvoiceFile.FileName}");
                using (var stream = new FileStream(invoicePath, FileMode.Create))
                {
                    commercialInvoiceFile.CopyTo(stream);
                }
                quote.CommercialInvoicePath = "/uploads/" + Path.GetFileName(invoicePath);
            }

            // 🔹 Save to DB
            _context.Quotes.Add(quote);
            _context.SaveChanges();

            // 🔹 Generate PDF
            string pdfDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
            if (!Directory.Exists(pdfDir))
                Directory.CreateDirectory(pdfDir);

            string pdfPath = Path.Combine(pdfDir, $"quote_{quote.Id}.pdf");
            GenerateQuotePdf(quote, pdfPath);

            // 🔹 SweetAlert success message
            ViewBag.SuccessMessage = $"Quote {quote.QuoteNumber} submitted successfully!";
            ViewBag.WaybillPath = Url.Content($"~/files/quote_{quote.Id}.pdf");

            return View("RequestQuote", quote);
        }
        else
        {
            // 🔹 Debug validation errors
            foreach (var kvp in ModelState)
            {
                foreach (var error in kvp.Value.Errors)
                {
                    Console.WriteLine($"Field: {kvp.Key}, Error: {error.ErrorMessage}");
                }
            }
        }

        return View("RequestQuote", quote);
    }

    // 🔹 PDF generation method
    private void GenerateQuotePdf(Quote quote, string filePath)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Header()
                    .Text($"Quote Request - {quote.QuoteNumber}")
                    .FontSize(20).Bold();

                page.Content().Column(col =>
                {
                    col.Item().Text($"Shipment Type: {quote.ShipmentType}");
                    col.Item().Text($"IncoTerm: {quote.IncoTerm}");
                    col.Item().Text($"Collection Date: {quote.CollectionDate:yyyy-MM-dd}");
                    col.Item().Text($"Shipper Notes: {quote.ShipperNotes}");

                    col.Item().Text("Collection Details").Bold();
                    col.Item().Text($"{quote.CollectionCompanyName}, {quote.CollectionStreet}, {quote.CollectionCity}, {quote.CollectionCountry}");
                    col.Item().Text($"Contact: {quote.CollectionContactName} ({quote.CollectionContactNumber})");
                    col.Item().Text($"Emails: {quote.CollectionEmails}");

                    col.Item().Text("Delivery Details").Bold();
                    col.Item().Text($"{quote.DeliveryCompanyName}, {quote.DeliveryStreet}, {quote.DeliveryCity}, {quote.DeliveryCountry}");
                    col.Item().Text($"Contact: {quote.DeliveryContactName} ({quote.DeliveryContactNumber})");
                    col.Item().Text($"Emails: {quote.DeliveryEmails}");

                    col.Item().Text("Pieces").Bold();
                    if (quote.Pieces != null)
                    {
                        foreach (var p in quote.Pieces)
                        {
                            col.Item().Text($"Qty {p.Quantity} - {p.Weight}kg, {p.Length}x{p.Width}x{p.Height} cm");
                        }
                    }

                    col.Item().Text("Uploaded Documents").Bold();
                    if (!string.IsNullOrEmpty(quote.MSDSPath))
                        col.Item().Text($"MSDS: {quote.MSDSPath}");
                    if (!string.IsNullOrEmpty(quote.CommercialInvoicePath))
                        col.Item().Text($"Commercial Invoice: {quote.CommercialInvoicePath}");
                });

                page.Footer()
                    .AlignCenter()
                    .Text($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}");
            });
        });

        document.GeneratePdf(filePath);
    }
}
