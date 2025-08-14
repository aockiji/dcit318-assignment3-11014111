namespace GradingSystem.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Score { get; set; }

        public Student(int id, string fullName, int score)
        {
            Id = id;
            FullName = fullName;
            Score = score;
        }

        public char GetGrade()
        {
            switch (Score)
            {
                case >= 80:
                    return 'A';
                case >= 70:
                    return 'B';
                case >= 60:
                    return 'C';
                case >= 50:
                    return 'D';
                default:
                    return 'F';
            }
        }
    }
}
