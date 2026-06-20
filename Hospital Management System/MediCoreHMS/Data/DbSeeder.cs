using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MediCoreHMS.Models;

namespace MediCoreHMS.Data
{
    // Seeds initial data based on team Registration Number 68090:
    //   - Last 2 digits (90 % 30 = 10) -> 10 patients seeded
    //   - First 2 digits (68 % 10 = 8)  -> 8 doctors seeded
    // See project documentation for full GCN / registration-number derivation.
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (!context.Doctors.Any())
            {
                var doctors = new Doctor[]
                {
                    new Doctor { Name = "Dr. Ahmed Khan", Specialization = "General Medicine", AssignedWard = "General", AvailabilityStatus = "Available", ConsultationSchedule = "Mon-Fri 9am-2pm" },
                    new Doctor { Name = "Dr. Sara Ali", Specialization = "Critical Care", AssignedWard = "ICU", AvailabilityStatus = "Available", ConsultationSchedule = "Mon-Sun 8am-8pm" },
                    new Doctor { Name = "Dr. Bilal Sheikh", Specialization = "Cardiology", AssignedWard = "ICU", AvailabilityStatus = "Busy", ConsultationSchedule = "Mon-Fri 10am-4pm" },
                    new Doctor { Name = "Dr. Ayesha Raza", Specialization = "Obstetrics & Gynecology", AssignedWard = "Maternity", AvailabilityStatus = "Available", ConsultationSchedule = "Mon-Sat 9am-5pm" },
                    new Doctor { Name = "Dr. Hassan Iqbal", Specialization = "Pediatrics", AssignedWard = "Pediatric", AvailabilityStatus = "Available", ConsultationSchedule = "Mon-Fri 9am-3pm" },
                    new Doctor { Name = "Dr. Fatima Noor", Specialization = "Pediatrics", AssignedWard = "Pediatric", AvailabilityStatus = "OffDuty", ConsultationSchedule = "Tue-Sat 10am-2pm" },
                    new Doctor { Name = "Dr. Usman Tariq", Specialization = "Internal Medicine", AssignedWard = "General", AvailabilityStatus = "Busy", ConsultationSchedule = "Mon-Fri 8am-1pm" },
                    new Doctor { Name = "Dr. Mehwish Anwar", Specialization = "Gynecology", AssignedWard = "Maternity", AvailabilityStatus = "Available", ConsultationSchedule = "Mon-Thu 11am-6pm" }
                };
                context.Doctors.AddRange(doctors);
                context.SaveChanges();
            }

            if (!context.Patients.Any())
            {
                var patients = new Patient[]
                {
                    new Patient { Name = "Imran Sheikh", Age = 45, Gender = "Male", Phone = "03001234567", Address = "Gulshan-e-Iqbal, Karachi", MedicalHistory = "Hypertension", EntryType = "OPD", RegistrationDate = DateTime.Now.AddDays(-5) },
                    new Patient { Name = "Zainab Malik", Age = 29, Gender = "Female", Phone = "03011234567", Address = "DHA Phase 5, Karachi", MedicalHistory = "Pregnancy - 3rd trimester", EntryType = "OPD", RegistrationDate = DateTime.Now.AddDays(-4) },
                    new Patient { Name = "Ali Raza", Age = 8, Gender = "Male", Phone = "03021234567", Address = "North Nazimabad, Karachi", MedicalHistory = "Asthma", EntryType = "Emergency", RegistrationDate = DateTime.Now.AddDays(-3) },
                    new Patient { Name = "Sana Tariq", Age = 34, Gender = "Female", Phone = "03031234567", Address = "Clifton, Karachi", MedicalHistory = "No major history", EntryType = "OPD", RegistrationDate = DateTime.Now.AddDays(-2) },
                    new Patient { Name = "Kamran Aziz", Age = 60, Gender = "Male", Phone = "03041234567", Address = "Malir, Karachi", MedicalHistory = "Cardiac arrhythmia, diabetic", EntryType = "Emergency", RegistrationDate = DateTime.Now.AddDays(-2) },
                    new Patient { Name = "Hira Saeed", Age = 5, Gender = "Female", Phone = "03051234567", Address = "PECHS, Karachi", MedicalHistory = "Seasonal flu", EntryType = "OPD", RegistrationDate = DateTime.Now.AddDays(-1) },
                    new Patient { Name = "Faisal Mehmood", Age = 52, Gender = "Male", Phone = "03061234567", Address = "Federal B Area, Karachi", MedicalHistory = "Post-surgical recovery", EntryType = "OPD", RegistrationDate = DateTime.Now.AddDays(-1) },
                    new Patient { Name = "Nadia Yousuf", Age = 27, Gender = "Female", Phone = "03071234567", Address = "Korangi, Karachi", MedicalHistory = "Pregnancy - 1st trimester", EntryType = "OPD", RegistrationDate = DateTime.Now },
                    new Patient { Name = "Omar Farooq", Age = 70, Gender = "Male", Phone = "03081234567", Address = "Saddar, Karachi", MedicalHistory = "Chronic kidney disease", EntryType = "Emergency", RegistrationDate = DateTime.Now },
                    new Patient { Name = "Mariam Habib", Age = 3, Gender = "Female", Phone = "03091234567", Address = "Gulistan-e-Johar, Karachi", MedicalHistory = "Fever, dehydration", EntryType = "Emergency", RegistrationDate = DateTime.Now }
                };
                context.Patients.AddRange(patients);
                context.SaveChanges();
            }

            if (!context.Admissions.Any())
            {
                var doctorList = context.Doctors.ToList();
                var patientList = context.Patients.ToList();

                Doctor DoctorFor(string ward) => doctorList.First(d => d.AssignedWard == ward);
                Patient PatientByName(string name) => patientList.First(p => p.Name == name);

                var admissions = new Admission[]
                {
                    new Admission { PatientId = PatientByName("Ali Raza").PatientId, DoctorId = DoctorFor("Pediatric").DoctorId, Ward = "Pediatric", BedNumber = 1, AdmissionDate = DateTime.Now.AddDays(-3), Status = "Admitted", DiagnosisNotes = "Acute asthma attack, under observation." },
                    new Admission { PatientId = PatientByName("Kamran Aziz").PatientId, DoctorId = DoctorFor("ICU").DoctorId, Ward = "ICU", BedNumber = 1, AdmissionDate = DateTime.Now.AddDays(-2), Status = "Admitted", DiagnosisNotes = "Cardiac monitoring, stable arrhythmia." },
                    new Admission { PatientId = PatientByName("Zainab Malik").PatientId, DoctorId = DoctorFor("Maternity").DoctorId, Ward = "Maternity", BedNumber = 1, AdmissionDate = DateTime.Now.AddDays(-4), Status = "Admitted", DiagnosisNotes = "Routine prenatal monitoring." },
                    new Admission { PatientId = PatientByName("Faisal Mehmood").PatientId, DoctorId = DoctorFor("General").DoctorId, Ward = "General", BedNumber = 1, AdmissionDate = DateTime.Now.AddDays(-6), Status = "PendingDischarge", DiagnosisNotes = "Recovering well post-surgery, discharge planned." },
                    new Admission { PatientId = PatientByName("Omar Farooq").PatientId, DoctorId = DoctorFor("General").DoctorId, Ward = "General", BedNumber = 2, AdmissionDate = DateTime.Now, Status = "Admitted", DiagnosisNotes = "CKD flare-up, fluid management in progress." },
                    new Admission { PatientId = PatientByName("Mariam Habib").PatientId, DoctorId = DoctorFor("Pediatric").DoctorId, Ward = "Pediatric", BedNumber = 2, AdmissionDate = DateTime.Now, Status = "Admitted", DiagnosisNotes = "IV fluids for dehydration, fever monitored." },
                    new Admission { PatientId = PatientByName("Imran Sheikh").PatientId, DoctorId = DoctorFor("General").DoctorId, Ward = "General", BedNumber = 3, AdmissionDate = DateTime.Now.AddDays(-10), DischargeDate = DateTime.Now.AddDays(-7), Status = "Discharged", DiagnosisNotes = "Hypertension stabilized, discharged with medication." }
                };
                context.Admissions.AddRange(admissions);
                context.SaveChanges();
            }
        }
    }
}