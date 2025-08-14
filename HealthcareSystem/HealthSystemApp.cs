using HealthcareSystem.Models;

namespace HealthcareSystem
{
    internal class HealthSystemApp
    {
        Repository<Patient> _patientRepo = new Repository<Patient>();
        Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
        Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Kuzan", 49, "Male"));
            _patientRepo.Add(new Patient(2, "Borsalino", 58, "Male"));
            _patientRepo.Add(new Patient(3, "Sakazuki", 55, "Male"));

            _prescriptionRepo.Add(new Prescription(1, 1, "Aspirin", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(2, 1, "Ibuprofen", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(3, 2, "Paracetamol", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(4, 2, "Vitamin C", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(5, 3, "Metformin", DateTime.Now));
        }
        public void BuildPrescriptionMap()
        {
            foreach (var prescription in _prescriptionRepo.GetAll())
            {
                if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                {
                    _prescriptionMap[prescription.PatientId] = new List<Prescription>();
                }
                _prescriptionMap[prescription.PatientId].Add(prescription);
            }
        }

        public void PrintAllPatients()
        {
            foreach (var patient in _patientRepo.GetAll())
            {
                Console.WriteLine($"ID: {patient.Id}, Name: {patient.Name}, Age: {patient.Age}");
            }
        }
        public void PrintPrescriptionsForPatient(int patientId)
        {
            if (_prescriptionMap.TryGetValue(patientId, out var prescriptions))
            {
                Console.WriteLine($"Prescriptions for Patient ID {patientId}:");
                foreach (var prescription in prescriptions)
                {
                    Console.WriteLine($"- {prescription.MedicationName} (Issued on: {prescription.DateIssued})");
                }
            }
            else
            {
                Console.WriteLine($"No prescriptions found for Patient ID {patientId}.");
            }
        }
    }
}
