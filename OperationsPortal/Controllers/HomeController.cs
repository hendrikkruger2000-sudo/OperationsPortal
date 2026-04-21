using Microsoft.AspNetCore.Mvc;
using OperationsPortal.Models;
using System.Diagnostics;

namespace OperationsPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;


        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context ?? throw new ArgumentNullException(nameof(context));

        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public IActionResult TrackShipment()
        {
            return View(new ShipmentTrackingModel());
        }

        [HttpPost]
        public IActionResult TrackShipment(ShipmentTrackingModel model)
        {
            if (string.IsNullOrEmpty(model.ShipmentReference))
            {
                ModelState.AddModelError("ShipmentReference", "Please enter your Shipment Reference.");
                return View(model);
            }

            var collection = _context.Collections
                .FirstOrDefault(c => c.ShipmentReference == model.ShipmentReference);

            if (collection == null)
            {
                ModelState.AddModelError("", "No record found with that Shipment Reference.");
                return View(model);
            }

            // ✅ Use the new Status column
            model.LastUpdated = collection.CollectionDate;
            model.Update = collection.ShipmentUpdate ?? "No updates yet";

            return View(model);
        }

    }
}

