using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCoreHMS.Models
{
    public class Admission
    {
        public int AdmissionId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public Doctor Doctor { get; set; }

        [Required]
        public string Ward { get; set; } // General, ICU, Maternity, Pediatric

        [Required]
        [Range(1, 100, ErrorMessage = "Enter a valid bed number")]
        public int BedNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? DischargeDate { get; set; }

        [Required]
        public string Status { get; set; } = "Admitted"; // Admitted, PendingDischarge, Discharged

        [DataType(DataType.MultilineText)]
        public string DiagnosisNotes { get; set; }
    }
}