namespace SonderborgLibrary.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var library = new Library();

            // Without an Admin nobody can create users, so set one up on first start.
            if (library.GetUsersByRole(Role.Admin).Count == 0)
            {
                CreateFirstAdmin(library);
            }

            var ui = new ConsoleUI(library);
            ui.Run();
        }

        private static void CreateFirstAdmin(Library library)
        {
            Console.WriteLine("No administrator exists yet. Please create the first Admin.");

            string name = InputValidator.ReadText("Name: ");
            int age = InputValidator.ReadInt("Age: ", 0, 130);
            string ssn = InputValidator.ReadSsn("Social security number (e.g. 010190-1234): ");

            library.AddUser(new Admin(1, name, age, ssn, library));
            Console.WriteLine($"Admin '{name}' created. Choose Admin to log in.");
        }
    }
}
