namespace HealthcareSystem;

public class Program
{
    static void Main()
    {
        var healthSystemApp = new HealthSystemApp();
        healthSystemApp.SeedData();
        healthSystemApp.BuildPrescriptionMap();
        healthSystemApp.PrintAllPatients();
        healthSystemApp.PrintPrescriptionsForPatient(1);
    }
}