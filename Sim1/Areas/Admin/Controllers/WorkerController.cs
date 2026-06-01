using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RealSimulation1.DAL;
using RealSimulation1.Models;
using RealSimulation1.Utilities.Enums;
using RealSimulation1.Utilities.Extentions;
using RealSimulation1.ViewModels.Worker;
using System.Reflection.Metadata.Ecma335;
using static System.Net.Mime.MediaTypeNames;

namespace RealSimulation1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WorkerController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.ToListAsync();
            return View(workers);
        }




        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            if (!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "xeta var TYPE");
                return View();
            }

            if (!createVM.Photo.ValidateSize(3, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "xeta var SIZE");
                return View();
            }


            Worker worker = new Worker
            {
                Name = createVM.Name,
                Job = createVM.Job,
                Image = await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images"),
            };
            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Worker worker = _context.Workers.FirstOrDefault(w => w.Id == id);
            if (worker == null) return NotFound();
            return View(worker);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Worker worker = _context.Workers.FirstOrDefault(w => w.Id == id);
            if (worker == null) return NotFound();

            worker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }








        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Worker worker = _context.Workers.FirstOrDefault(w => w.Id == id);
            if (worker == null) return NotFound();

            UpdateVM updateVM = new UpdateVM
            {
                Name = worker.Name,
                Job = worker.Job,
                Image = worker.Image,
            };
            return View(updateVM);
        }




        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null || id<1) return BadRequest();
            Worker worker = _context.Workers.FirstOrDefault(w=> w.Id == id);

            if(worker == null) return NotFound();
            if(!ModelState.IsValid)
            {
                return View(updateVM);
            }


            if(updateVM.Photo != null)
            {
                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "xeta var TYPE");
                    return View();
                }

                if (!updateVM.Photo.ValidateSize(3, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "xeta var SIZE");
                    return View();
                }


                worker.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                worker.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");
            }

            worker.Name = updateVM.Name;
            worker.Job=updateVM.Job;


            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }




    }
}
