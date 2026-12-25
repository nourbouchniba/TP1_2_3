using Microsoft.AspNetCore.Mvc.Rendering;
using TP2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP2.Data;

namespace TP2.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _context;

        public CustomerController(RentalDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var query = _context.Customers
                .Include(c => c.MembershipType)
                .AsNoTracking();

            var sql = query.ToQueryString();

            var customers = query.ToList();

            ViewBag.SqlQuery = sql;

            return View(customers);
        }
        public IActionResult IndexSelect()
{
    var query = _context.Customers
        .AsNoTracking()
        .Select(c => new CustomerViewModel
        {
            Name = c.Name,
            Email = c.Email,
            MembershipName = c.MembershipType!.Name,
            DiscountPercent = c.MembershipType.DiscountPercent
        });

    ViewBag.SqlQuery = query.ToQueryString();

    var customers = query.ToList();

    return View("IndexSelect", customers);
}

// GET: Customer/Create
public IActionResult Create()
{
    LoadMemberships();
    return View();
}

// POST: Customer/Create
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Customer customer)
{
    if (!ModelState.IsValid)
{
    ViewBag.Errors = ModelState.Values
        .SelectMany(v => v.Errors)
        .Select(e => e.ErrorMessage)
        .ToList();

    LoadMemberships();
    return View(customer);
}

    _context.Customers.Add(customer);
    _context.SaveChanges();

    return RedirectToAction(nameof(Index));
}

// Charger les types d'abonnement
private void LoadMemberships()
{
    ViewBag.MembershipTypes = new SelectList(
        _context.MembershipTypes.AsNoTracking().ToList(),
        "Id",
        "Name"
    );
}

    }
}
