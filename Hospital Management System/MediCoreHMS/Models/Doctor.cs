using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCoreHMS.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; }

        [Required]
        public string AssignedWard { get; set; } // General, ICU, Maternity, Pediatric

        [Required]
        public string AvailabilityStatus { get; set; } // Available, Busy, OffDuty

        [Required]
        [StringLength(150)]
        public string ConsultationSchedule { get; set; } // e.g. "Mon-Fri 9am-2pm"

        // Navigation property - one doctor can have multiple admissions/patients
        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    }
}