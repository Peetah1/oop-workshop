
namespace SonderborgLibrary.UI
{
    public class ConsoleUI
    {
        private readonly Library _library;

        public ConsoleUI(Library library)
        {
            _library = library ?? throw new ArgumentNullException(nameof(library));
        }

        public void Run()
        {
            Console.WriteLine("=== Sønderborg Library – Digital Media Platform ===");

            while (true)
            {
                Console.WriteLine("\nSelect your role (or 0 to exit):");
                Role? selectedRole = SelectRole();
                if (selectedRole == null)
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                User? selectedUser = SelectUser(selectedRole.Value);
                if (selectedUser == null)
                {
                    continue;
                }

                Menu menu = MenuFactory.Create(selectedUser, _library);
                menu.Show();
            }
        }

        private Role? SelectRole()
        {
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Employee");
            Console.WriteLine("3. Borrower");
            Console.WriteLine("0. Exit");

            int choice = InputValidator.ReadInt("Choice: ", 0, 3);
            return choice switch
            {
                1 => Role.Admin,
                2 => Role.Employee,
                3 => Role.Borrower,
                _ => null
            };
        }

        private User? SelectUser(Role role)
        {
            List<User> users = _library.GetUsersByRole(role);
            if (users.Count == 0)
            {
                Console.WriteLine($"No users registered under the role {role}.");
                return null;
            }

            Console.WriteLine($"\nSelect {role} profile:");
            for (int i = 0; i < users.Count; i++)
            {
                // NFR-07: Do not expose SSN to Borrowers (or in general selection lists)
                Console.WriteLine($"{i + 1}. {users[i].Name} (ID: {users[i].Id})");
            }
            Console.WriteLine("0. Back");

            int choice = InputValidator.ReadInt("Choice: ", 0, users.Count);
            return choice == 0 ? null : users[choice - 1];
        }
    }
}