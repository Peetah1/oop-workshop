
namespace SonderborgLibrary.UI
{
    public static class InputValidator
    {
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int result) && result >= min && result <= max)
                {
                    return result;
                }

                Console.WriteLine($"Invalid input. Please enter a whole number between {min} and {max}.");
            }
        }

        public static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 2024-05-15).");
            }
        }

        public static string ReadSsn(string prompt)
        {
           
            var ssnPattern = new Regex(@"^\d{6}-?\d{4}$");

            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(input) && ssnPattern.IsMatch(input))
                {
                    return input;
                }

                Console.WriteLine("Invalid SSN format. Expected 10 digits (e.g., 010190-1234).");
            }
        }

        public static int ReadMenuChoice(int optionCount)
        {
            return ReadInt("Select an option: ", 0, optionCount);
        }
    }
}