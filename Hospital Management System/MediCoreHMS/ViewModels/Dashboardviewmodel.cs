using System.Collections.Generic;
using MediCoreHMS.Models;

namespace MediCoreHMS.ViewModels
{
    public class DashboardViewModel
    {
        public List<WardOccupancyStat> WardOccupancy { get; set; } = new List<WardOccupancyStat>();
        public List<Admission> PendingDischarges { get; set; } = new List<Admission>();

        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int ExpectedSeededPatients { get; set; }
        public int ExpectedSeededDoctors { get; set; }

        public int TotalAdmissions { get; set; }
        public int ActiveAdmissions { get; set; }
        public int EmergencyPatientsToday { get; set; }
    }

    public class WardOccupancyStat
    {
        public string WardName { get; set; }
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public double OccupancyPercent { get; set; }
    }
}