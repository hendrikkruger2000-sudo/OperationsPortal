using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperationsPortal.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace OperationsPortal.Controllers
{
    public class CollectionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CollectionController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /Collection/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Collection/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CollectionRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                              .Select(e => e.ErrorMessage);
                Console.WriteLine("❌ ModelState invalid: " + string.Join(", ", errors));
                return View(model);
            }

            try
            {
                // ✅ Handle file uploads
                var fileNames = new List<string>();

                if (model.DocumentFiles != null && model.DocumentFiles.Count > 0)
                {
                    var uploadDir = Path.Combine(_environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadDir);

                    foreach (var file in model.DocumentFiles)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var filePath = Path.Combine(uploadDir, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        fileNames.Add(filePath);
                    }
                }
                else
                {
                    ModelState.AddModelError("DocumentFiles", "At least one document is required.");
                    return View(model);
                }

                // ✅ Generate shipment reference BEFORE using it
                int nextId = (_context.Collections.Any() ? _context.Collections.Max(c => c.Id) : 0) + 1;
                string shipmentRef = $"SHP{nextId:D6}";

                // ✅ Create the entity
                var collection = new Collection
                {
                    ShipmentType = model.ShipmentType,
                    IncoTerm = model.IncoTerm,
                    CollectionDate = model.CollectionDate,
                    ShipperNotes = model.ShipperNotes,

                    Documents = string.Join(",", fileNames),
                    UploadedDocuments = string.Join(",", fileNames),

                    CollectionCompanyName = model.CollectionCompanyName,
                    CollectionStreet = model.CollectionStreet,
                    CollectionStreetNumber = model.CollectionStreetNumber,
                    CollectionSuburb = model.CollectionSuburb,
                    CollectionCity = model.CollectionCity,
                    CollectionPostalCode = model.CollectionPostalCode,
                    CollectionCountry = model.CollectionCountry,
                    CollectionRegion = model.CollectionRegion,
                    CollectionContactName = model.CollectionContactName,
                    CollectionContactNumber = model.CollectionContactNumber,
                    CollectionEmails = model.CollectionEmails,

                    DeliveryCompanyName = model.DeliveryCompanyName,
                    DeliveryStreet = model.DeliveryStreet,
                    DeliveryStreetNumber = model.DeliveryStreetNumber,
                    DeliverySuburb = model.DeliverySuburb,
                    DeliveryCity = model.DeliveryCity,
                    DeliveryPostalCode = model.DeliveryPostalCode,
                    DeliveryCountry = model.DeliveryCountry,
                    DeliveryRegion = model.DeliveryRegion,
                    DeliveryContactName = model.DeliveryContactName,
                    DeliveryContactNumber = model.DeliveryContactNumber,
                    DeliveryEmails = model.DeliveryEmails,

                    ShipmentReference = shipmentRef,
                    ShipmentUpdate = "Collection Booked",
                    AllocatedTo = "Unassigned",
                    WaybillNumber = "TBA",
                };

                foreach (var piece in model.Pieces)
                {
                    collection.Pieces.Add(new CollectionPiece
                    {
                        Length = piece.Length,
                        Width = piece.Width,
                        Height = piece.Height,
                        Weight = piece.Weight,
                        Quantity = piece.Quantity
                    });
                }

                _context.Collections.Add(collection);
                await _context.SaveChangesAsync();

                // ✅ Generate waybill PDF
                var waybillDir = Path.Combine(_environment.WebRootPath, "waybills");
                Directory.CreateDirectory(waybillDir);

                var waybillFile = Path.Combine(waybillDir, $"{collection.ShipmentReference}.pdf");
                WaybillPdfGenerator.Generate(collection, waybillFile);

                TempData["WaybillPath"] = Url.Action("DownloadWaybill", "Collection", new { id = collection.Id });
                TempData["CollectionSuccess"] = $"Collection {collection.ShipmentReference} created successfully!";
                return RedirectToAction("Create");
            }
            catch (Exception ex)
            {
                return BadRequest("❌ Error: " + ex.Message);
            }
        }

        // GET: /Collection/DownloadWaybill/5
        [HttpGet]
        public async Task<IActionResult> DownloadWaybill(int id)
        {
            var fileName = $"Waybill_{id}.pdf";
            var waybillPath = Path.Combine(_environment.WebRootPath, "waybills", fileName);

            if (!System.IO.File.Exists(waybillPath))
                return NotFound();

            var fileBytes = await System.IO.File.ReadAllBytesAsync(waybillPath);
            return File(fileBytes, "application/pdf", fileName);
        }

        // GET: /Collection/CollectionConfirmation/5
        [HttpGet]
        public async Task<IActionResult> CollectionConfirmation(int id)
        {
            var collection = await _context.Collections
                .Include(c => c.Pieces)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (collection == null)
                return NotFound();

            return View(collection);
        }

        // GET: /Collection/TrackShipment
        [HttpGet]
        public IActionResult TrackShipment()
        {
            return View("~/Views/Home/TrackShipment.cshtml", new ShipmentTrackingModel());
        }

        [HttpPost]
        public IActionResult TrackShipment(ShipmentTrackingModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ShipmentReference))
            {
                ModelState.AddModelError("", "Please enter a shipment reference.");
                return View("~/Views/Home/TrackShipment.cshtml", model);
            }

            var shipment = _context.Collections
                .Include(c => c.Pieces) // include pieces for weight/quantity
                .FirstOrDefault(c => c.ShipmentReference == model.ShipmentReference);

            if (shipment == null)
            {
                ModelState.AddModelError("", "Shipment not found.");
                return View("~/Views/Home/TrackShipment.cshtml", model);
            }

            // Calculate totals
            var totalWeight = shipment.Pieces.Sum(p => p.Weight * p.Quantity);
            var totalQuantity = shipment.Pieces.Sum(p => p.Quantity);

            var trackingModel = new ShipmentTrackingModel
            {
                ShipmentReference = shipment.ShipmentReference,
                WaybillNumber = shipment.WaybillNumber,
                Weight = totalWeight,
                Quantity = totalQuantity,
                Status = shipment.Service ?? shipment.ShipmentUpdate,
                LastUpdated = shipment.LastUpdated ?? DateTime.Now,
                Update = shipment.ShipmentUpdate
            };

            return View("~/Views/Home/TrackShipment.cshtml", trackingModel);
        }
    }
}
