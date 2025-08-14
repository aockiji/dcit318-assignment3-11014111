using GradingSystem.Models;

namespace GradingSystem
{
    internal class StudentResultProcessor
    { 
        public StudentResultProcessor() { }
        public List<Student> ReadStudentsFromFile(string inputFilePath)
        {
            List<Student> studentsInfo = new List<Student>();
            int lineNum = 0;

            using (var reader = new StreamReader(inputFilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNum++;
                    try
                    {
                        var parts = line.Split(',');
                        if (parts.Length != 3)
                        {
                            throw new MissingFieldException($"Line {lineNum}: Expected 3 fields but found {parts.Length}");
                        }
                        if (!int.TryParse(parts[0].Trim(), out int id))
                        {
                            throw new InvalidScoreFormatException($"Line {lineNum}: Invalid ID format '{parts[0]}'");
                        }
                        if (!int.TryParse(parts[2].Trim(), out int score))
                        {
                            throw new InvalidScoreFormatException($"Line {lineNum}: Invalid score format '{parts[2]}'");
                        }
                        if (score < 0 || score > 100)
                        {
                            throw new InvalidScoreFormatException($"Line {lineNum}: Score must be between 0 and 100");
                        }
                        studentsInfo.Add(new Student(
                            id: id,
                            fullName: parts[1].Trim(),
                            score: score
                        ));
                    }
                    catch (MissingFieldException)
                    {
                        throw; 
                    }
                    catch (InvalidScoreFormatException)
                    {
                        throw; 
                    }
                    catch (Exception e)
                    {
                        throw new Exception($"Line {lineNum}: Unexpected error - {e.Message}", e);
                    }
                }
            }
            return studentsInfo;
        }
        public void WriteReportToFile(List<Student> students, string outputFilePath)
        {
            using (var writer = new StreamWriter(outputFilePath))
            {
                foreach (var student in students)
                {
                    writer.WriteLine($"{student.FullName} (ID: {student.Id}): Score = {student.Score}, Grade = {student.GetGrade()}");
                }
            }
        }
    }
}
