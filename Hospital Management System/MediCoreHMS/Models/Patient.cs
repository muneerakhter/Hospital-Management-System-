using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCoreHMS.Models
{
    public class Patient
    {
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [Range(0, 150, ErrorMessage = "Age must be between 0 and 150")]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } // Male, Female, Other

        [Required]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        public string Phone { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        [DataType(DataType.MultilineText)]
        public string MedicalHistory { get; set; }

        [Required]
        public string EntryType { get; set; } // Emergency or OPD

        [Required]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Navigation property - one patient can have multiple admissions over time
        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    }
}