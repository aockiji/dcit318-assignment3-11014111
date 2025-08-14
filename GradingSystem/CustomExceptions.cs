namespace GradingSystem
{
    class InvalidScoreFormatException : Exception
    {
        // Triggered if the score cannot be converted to an integer.
        public InvalidScoreFormatException(string message) : base(message) { }
    }
    class MissingFieldException : Exception
    {
        // Triggered if any required field is missing in the input line(e.g.only 2 values instead of 3).
        public MissingFieldException(string message) : base(message) { }
    }
}
