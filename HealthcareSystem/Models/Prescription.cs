namespace HealthcareSystem.Models
{
    internal class Prescription
    {
        public int Id { get; }
        public int PatientId { get; }
        public string MedicationName { get; }
        public DateTime DateIssued { get; }
        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            this.Id = id;
            this.PatientId = patientId;
            this.MedicationName = medicationName;
            this.DateIssued = dateIssued;
        }
    }
}
