using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MediCoreHMS.Data;
using MediCoreHMS.Models;

namespace MediCoreHMS.Controllers
{
    public class AdmissionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Ward capacities driven by team registration number (68090)
        // Documented in project report: baseline capacities confirmed via middle digit
        public static readonly System.Collections.Generic.Dictionary<string, int> WardCapacity =
            new System.Collections.Generic.Dictionary<string, int>
        {
            { "General", 20 },
            { "ICU", 10 },
            { "Maternity", 10 },
            { "Pediatric", 10 }
        };

        public AdmissionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admissions
        public async Task<IActionResult> Index(string wardFilter, string statusFilter)
        {
            var admissions = _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(wardFilter))
            {
                admissions = admissions.Where(a => a.Ward == wardFilter);
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                admissions = admissions.Where(a => a.Status == statusFilter);
            }

            ViewBag.WardFilter = wardFilter;
            ViewBag.StatusFilter = statusFilter;

            return View(await admissions.OrderByDescending(a => a.AdmissionDate).ToListAsync());
        }

        // GET: Admissions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AdmissionId == id);

            if (admission == null) return NotFound();

            return View(admission);
        }

        // GET: Admissions/Create
        public IActionResult Create()
        {
            ViewBag.PatientId = new SelectList(_context.Patients.OrderBy(p => p.Name), "PatientId", "Name");
            ViewBag.DoctorId = new SelectList(_context.Doctors.OrderBy(d => d.Name), "DoctorId", "Name");
            var admission = new Admission { AdmissionDate = DateTime.Now, Status = "Admitted" };
            return View(admission);
        }

        // POST: Admissions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientId,DoctorId,Ward,BedNumber,AdmissionDate,Status,DiagnosisNotes")] Admission admission)
        {
            // LINQ check: prevent assigning a bed that's already occupied in the same ward
            bool bedTaken = await _context.Admissions.AnyAsync(a =>
                a.Ward == admission.Ward &&
                a.BedNumber == admission.BedNumber &&
                a.Status != "Discharged");

            if (bedTaken)
            {
                ModelState.AddModelError("BedNumber", $"Bed {admission.BedNumber} in {admission.Ward} ward is already occupied.");
            }

            // Validate bed number against ward capacity
            if (WardCapacity.ContainsKey(admission.Ward) && admission.BedNumber > WardCapacity[admission.Ward])
            {
                ModelState.AddModelError("BedNumber", $"{admission.Ward} ward only has {WardCapacity[admission.Ward]} beds.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(admission);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PatientId = new SelectList(_context.Patients.OrderBy(p => p.Name), "PatientId", "Name", admission.PatientId);
            ViewBag.DoctorId = new SelectList(_context.Doctors.OrderBy(d => d.Name), "DoctorId", "Name", admission.DoctorId);
            return View(admission);
        }

        // GET: Admissions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var admission = await _context.Admissions.FindAsync(id);
            if (admission == null) return NotFound();

            ViewBag.PatientId = new SelectList(_context.Patients.OrderBy(p => p.Name), "PatientId", "Name", admission.PatientId);
            ViewBag.DoctorId = new SelectList(_context.Doctors.OrderBy(d => d.Name), "DoctorId", "Name", admission.DoctorId);
            return View(admission);
        }

        // POST: Admissions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AdmissionId,PatientId,DoctorId,Ward,BedNumber,AdmissionDate,DischargeDate,Status,DiagnosisNotes")] Admission admission)
        {
            if (id != admission.AdmissionId) return NotFound();

            // LINQ check: bed conflict excluding this admission's own record
            bool bedTaken = await _context.Admissions.AnyAsync(a =>
                a.AdmissionId != admission.AdmissionId &&
                a.Ward == admission.Ward &&
                a.BedNumber == admission.BedNumber &&
                a.Status != "Discharged");

            if (bedTaken)
            {
                ModelState.AddModelError("BedNumber", $"Bed {admission.BedNumber} in {admission.Ward} ward is already occupied.");
            }

            // Auto-set discharge date when status changes to Discharged
            if (admission.Status == "Discharged" && admission.DischargeDate == null)
            {
                admission.DischargeDate = DateTime.Now;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(admission);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdmissionExists(admission.AdmissionId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PatientId = new SelectList(_context.Patients.OrderBy(p => p.Name), "PatientId", "Name", admission.PatientId);
            ViewBag.DoctorId = new SelectList(_context.Doctors.OrderBy(d => d.Name), "DoctorId", "Name", admission.DoctorId);
            return View(admission);
        }

        // GET: Admissions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.AdmissionId == id);

            if (admission == null) return NotFound();

            return View(admission);
        }

        // POST: Admissions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var admission = await _context.Admissions.FindAsync(id);
            if (admission != null)
            {
                _context.Admissions.Remove(admission);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admissions/Discharge/5 (quick-action button from Index)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Discharge(int id)
        {
            var admission = await _context.Admissions.FindAsync(id);
            if (admission == null) return NotFound();

            admission.Status = "Discharged";
            admission.DischargeDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool AdmissionExists(int id)
        {
            return _context.Admissions.Any(e => e.AdmissionId == id);
        }
    }
}