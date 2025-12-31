using FInalasp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FInalasp.Controllers
{
    public class StudentController : Controller
    {
        private readonly FinalaspDbContext _context;

        public StudentController(FinalaspDbContext context)
        {
            _context = context;
        }

        public IActionResult getall()
        {
            var result = _context.students.ToList();
            return View(result);
        }

        public IActionResult Create ()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create (int id, student std)
        {
            var find = _context.students.FirstOrDefault(x => x.Id == id);
            if(find  != null)
            {
                return Content("ALready Exists");
            }
            _context.students.Add(std);
            _context.SaveChanges();
            return RedirectToAction(nameof(getall)); 
        }

        public IActionResult edit(int id)
        {
            var find = _context.students.FirstOrDefault(x => x.Id == id);
            if (find == null)
            {
                return NotFound();
            }
            return View(find);
        }
        [HttpPost]
        public IActionResult edit(int id, student std)
        {
            if (id != std.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.students.Update(std);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(getall));

                }catch(Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Error updating: " + ex.Message);

                }
            }
            return View(std);
        }
        public IActionResult delete(int id)
        {
            var find = _context.students.FirstOrDefault(x => x.Id == id);
            if (find == null)
            {
                return NotFound();
            }
            return View(find);
        }
        [HttpPost]
        [ActionName("delete")]
        [ValidateAntiForgeryToken]
        public IActionResult deleteconfirm(int id)
        {
            var find = _context.students.FirstOrDefault(x => x.Id == id);
            if (find != null)
            {
                _context.students.Remove(find);
                _context.SaveChanges();
                return RedirectToAction(nameof(getall));
            }
            return NotFound();
        }
    }
}
