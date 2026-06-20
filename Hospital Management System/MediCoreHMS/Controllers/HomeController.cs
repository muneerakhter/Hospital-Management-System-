using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediCoreHMS.Data;
using MediCoreHMS.Models;
using MediCoreHMS.ViewModels;

namespace MediCoreHMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET: / or /Home/Index
        // GCN = 0 -> Dashboard must show Ward Occupancy % and Pending Discharges
        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel();

            // ---- Ward Occupancy % (GCN 0 mandatory widget) ----
            // LINQ: count non-discharged admissions grouped by ward
            var occupiedByWard = await _context.Admissions
                .Where(a => a.Status != "Discharged")
                .GroupBy(a => a.Ward)
                .Select(g => new { Ward = g.Key, Occupied = g.Count() })
                .ToListAsync();

            foreach (var ward in AdmissionsController.WardCapacity)
            {
                int occupied = occupiedByWard.FirstOrDefault(o => o.Ward == ward.Key)?.Occupied ?? 0;
                int capacity = ward.Value;
                double occupancyPercent = capacity > 0 ? (occupied * 100.0 / capacity) : 0;

                viewModel.WardOccupancy.Add(new WardOccupancyStat
                {
                    WardName = ward.Key,
                    TotalBeds = capacity,
                    OccupiedBeds = occupied,
                    OccupancyPercent = System.Math.Round(occupancyPercent, 1)
                });
            }

            // ---- Pending Discharges (GCN 0 mandatory widget) ----
            viewModel.PendingDischarges = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.Status == "PendingDischarge")
                .OrderBy(a => a.AdmissionDate)
                .ToListAsync();

            // ---- Registration-number-driven stats (mandatory per brief) ----
            // Reg# 68090 -> last 2 digits (90 % 30 = 10) seeded patients, first 2 digits (68 % 10 = 8) seeded doctors
            viewModel.TotalPatients = await _context.Patients.CountAsync();
            viewModel.TotalDoctors = await _context.Doctors.CountAsync();
            viewModel.ExpectedSeededPatients = 10;
            viewModel.ExpectedSeededDoctors = 8;

            // ---- Extra useful context stats ----
            viewModel.TotalAdmissions = await _context.Admissions.CountAsync();
            viewModel.ActiveAdmissions = await _context.Admissions.CountAsync(a => a.Status == "Admitted");
            viewModel.EmergencyPatientsToday = await _context.Patients
                .CountAsync(p => p.EntryType == "Emergency" && p.RegistrationDate.Date == System.DateTime.Today);

            return View(viewModel);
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
    }
}