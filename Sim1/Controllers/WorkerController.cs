using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealSimulation1.DAL;
using RealSimulation1.Models;

namespace RealSimulation1.Controllers
{
    public class WorkerController : Controller
    {
        public readonly AppDbContext _context;

        public WorkerController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.ToListAsync();
            return View(workers);
        }
    }
}
