using Bilet18.DAL;
using Bilet18.Models;
using Bilet18.Utilities.Enums;
using Bilet18.Utilities.Extentions;
using Bilet18.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet18.Areas.Admin.Controllers
{
    [Area("Admin")]
    //[Authorize(Roles = "Admin")]
    public class SlideController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public SlideController(AppDbContext context,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();   
            return View(slides);
        }


        public async Task<IActionResult> Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }


            if (!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "duzgun deyil");
                return View();
            }

            if (createVM.Photo.ValidateSize(2, FIleSize.KB))
            {
                ModelState.AddModelError("Photo", "size duzgun deyil");
                return View();
            }

            Slide slide = new Slide
            {
                Name = createVM.Name,
                Image = await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images"),
                Job = createVM.Job,
                Description = createVM.Description
            };

            await _context.Slides.AddAsync(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Detail(int? id)
        {
            if(id==null|| id<0) return BadRequest();
            Slide slide = await _context.Slides.FirstOrDefaultAsync(m => m.Id == id);
            if(slide == null) return NotFound();

            return View(slide);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 0) return BadRequest();
            Slide slide = await _context.Slides.FirstOrDefaultAsync(m => m.Id == id);
            if (slide == null) return NotFound();

            slide.Image.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Slides.Remove(slide);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }



        public async Task<IActionResult> Update(int? id)
        {

            if (id == null || id < 0) return BadRequest();
            Slide slide = await _context.Slides.FirstOrDefaultAsync(m => m.Id == id);
            if (slide == null) return NotFound();

            UpdateVM updateVM = new UpdateVM
            {
               
                Name = slide.Name,
                Image = slide.Image,
                Job = slide.Job,
                Description = slide.Description
            };

            return View(updateVM);

        }


        [HttpPost]
        public async Task<IActionResult> Update(int? id,UpdateVM updateVM)
        {
            if (id == null || id < 0) return BadRequest();
            Slide slide = await _context.Slides.FirstOrDefaultAsync(m => m.Id == id);
            if (slide == null) return NotFound();


            if(updateVM.Photo != null)
            {
                if (!ModelState.IsValid)
                {
                    return View();
                }


                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "duzgun deyil");
                    return View();
                }

                if (updateVM.Photo.ValidateSize(2, FIleSize.KB))
                {
                    ModelState.AddModelError("Photo", "size duzgun deyil");
                    return View();
                }

                slide.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                slide.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");

            }

            slide.Name=updateVM.Name;
            slide.Job = updateVM.Job;
            slide.Description = updateVM.Description;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


    }
}
