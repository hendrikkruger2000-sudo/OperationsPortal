using Microsoft.AspNetCore.Mvc;
using OperationsPortal.Models;
using OperationsPortal.Models;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Auth()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SignUp(User model)
    {
        if (ModelState.IsValid)
        {
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Username == model.Username || u.Email == model.Email);

            if (existingUser != null)
            {
                TempData["ErrorMessage"] = "An account already exists with this username or email.";
                return View("Auth");
            }

            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("Username", model.Username);

            // ✅ Instead of redirect, set TempData and return a confirmation view
            TempData["SuccessMessage"] = "Account created successfully!";
            TempData["UserId"] = model.Id; // optional if you want to use it later

            return View("AuthConfirmation"); // a simple view that just triggers SweetAlert
        }
        return View("Auth");
    }

    [HttpPost]
    public IActionResult Login(string Username, string Password)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Username == Username && u.Password == Password);

        if (user != null)
        {
            HttpContext.Session.SetString("Username", user.Username);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError("", "Invalid login attempt");
        return View("Auth");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}