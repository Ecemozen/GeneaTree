using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GeneaTree.Data;
using GeneaTree.Models;
using Microsoft.AspNetCore.Hosting;

namespace GeneaTree.Controllers
{
    public class PersonsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PersonsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Persons
        public async Task<IActionResult> Index()
        {
            var persons = await _context.Persons
    .Include(p => p.Mother)
    .Include(p => p.Father)
    .Include(p => p.Spouse)
    .ToListAsync();

            return View(persons);
        }
        // GET: Persons/SoyAgaci
        // GET: Persons/SoyAgaci
        public async Task<IActionResult> SoyAgaci()
        {
            var persons = await _context.Persons
                .Include(p => p.Mother)
                .Include(p => p.Father)
                .Include(p => p.Spouse)
                .Include(p => p.ChildrenFromMother)
                .Include(p => p.ChildrenFromFather)
                .AsNoTracking()
                .ToListAsync();

            return View(persons);
        }

        // GET: Persons/TamSoyAgaci
        public async Task<IActionResult> TamSoyAgaci()
        {
            var persons = await _context.Persons
                .Include(p => p.Mother)
                .Include(p => p.Father)
                .Include(p => p.Spouse)
                .Include(p => p.ChildrenFromMother)
                .Include(p => p.ChildrenFromFather)
                .AsNoTracking()
                .ToListAsync();

            return View(persons);
        }

        // GET: Persons/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var person = await _context.Persons
     .Include(p => p.Mother)
     .Include(p => p.Father)
     .Include(p => p.Spouse)
     .FirstOrDefaultAsync(p => p.Id == id);
            if (person == null)
                return NotFound();

            return View(person);
        }

        // GET: Persons/Create
        public IActionResult Create()
        {
            KisiListeleriniDoldur();
            return View();
        }

        // POST: Persons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Person person)
        {
            if (ModelState.IsValid)
            {
                if (person.PhotoFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "persons");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid() + Path.GetExtension(person.PhotoFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await person.PhotoFile.CopyToAsync(stream);
                    }

                    person.PhotoPath = "/images/persons/" + fileName;
                }

                _context.Add(person);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            KisiListeleriniDoldur();
            return View(person);
        }

        // GET: Persons/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var person = await _context.Persons
    .Include(p => p.Mother)
    .Include(p => p.Father)
    .Include(p => p.Spouse)
    .FirstOrDefaultAsync(p => p.Id == id);    

            if (person == null)
                return NotFound();

            KisiListeleriniDoldur();

            return View(person);
        }

        // POST: Persons/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, Person person)
        {
            if (id != person.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existingPerson = await _context.Persons.FindAsync(id);

                if (existingPerson == null)
                    return NotFound();

                existingPerson.FirstName = person.FirstName;
                existingPerson.LastName = person.LastName;
                existingPerson.Gender = person.Gender;
                existingPerson.Notes = person.Notes;
                existingPerson.MotherId = person.MotherId;
                existingPerson.FatherId = person.FatherId;
                existingPerson.SpouseId = person.SpouseId;

                if (person.PhotoFile != null)
                {
                    string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "persons");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid() + Path.GetExtension(person.PhotoFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await person.PhotoFile.CopyToAsync(stream);
                    }

                    existingPerson.PhotoPath = "/images/persons/" + fileName;
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            KisiListeleriniDoldur();

            return View(person);
        }

        // GET: Persons/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            
            if (id == null)
                return NotFound();

            var person = await _context.Persons
    .Include(p => p.Mother)
    .Include(p => p.Father)
    .Include(p => p.Spouse)
    .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return NotFound();

            return View(person);
        }


        // POST: Persons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
                return RedirectToAction(nameof(Index));

            var person = await _context.Persons
                .FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
                return RedirectToAction(nameof(Index));

            // Babasý bu kiþi olan çocuklar
            var fatherChildren = await _context.Persons
                .Where(p => p.FatherId == person.Id)
                .ToListAsync();

            foreach (var child in fatherChildren)
            {
                child.FatherId = null;
            }

            // Annesi bu kiþi olan çocuklar
            var motherChildren = await _context.Persons
                .Where(p => p.MotherId == person.Id)
                .ToListAsync();

            foreach (var child in motherChildren)
            {
                child.MotherId = null;
            }

            // Bu kiþinin eþi
            var spouse = await _context.Persons
                .FirstOrDefaultAsync(p => p.SpouseId == person.Id);

            if (spouse != null)
            {
                spouse.SpouseId = null;
            }

            // Kendi eþ baðlantýsýný da temizle
            person.SpouseId = null;

            // Ýliþkileri önce kaydet
            await _context.SaveChangesAsync();

            // Sonra kiþiyi sil
            _context.Persons.Remove(person);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        private bool PersonExists(int? id)
        {
            return _context.Persons.Any(e => e.Id == id);
        }

        private void KisiListeleriniDoldur()
        {
            var kisiler = _context.Persons
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.FirstName + " " + p.LastName
                })
                .ToList();

            ViewBag.Kisiler = kisiler;
        }
    }
}