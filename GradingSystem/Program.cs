using GradingSystem.Models;
using System.Diagnostics;
using System.IO;

namespace GradingSystem;

public class Program { 
    static void Main()
    {
        try
        {
            string inputF = "C:/Users/ADMIN/source/repos/dcit318-assignment3-11014111/GradingSystem/scores.txt";
            string outputF = "C:/Users/ADMIN/source/repos/dcit318-assignment3-11014111/GradingSystem/report.txt";
            StudentResultProcessor srp = new StudentResultProcessor();
            List<Student> students = srp.ReadStudentsFromFile(inputF);

            // Generate report
            srp.WriteReportToFile(students, outputF);

            Console.WriteLine($"Successfully processed {students.Count} students.");
            Console.WriteLine($"Report written to: {outputF}");
        }
        catch(FileNotFoundException e)
        {
            Console.WriteLine($"Error: Input file not found - {e.Message}");
        }
        catch(InvalidScoreFormatException e)
        {
            Console.WriteLine($"Error: Invalid score format - {e.Message}");
        }
        catch(MissingFieldException e)
        {
            Console.WriteLine($"Error: Missing field in input - {e.Message}");
        }
        catch(Exception e)
        {   
            Console.WriteLine($"Random Error: {e.Message}");
        }
    }
}