
namespace SonderborgLibrary.UI
{
    public class AdminMenu : EmployeeMenu
    {
        private readonly Admin _admin;

        public AdminMenu(User user, Library library) : base(user, library)
        {
            _admin = user as Admin ?? throw new ArgumentException("User must be an Admin.", nameof(user));
        }

        protected override List<string> GetOptions()
        {
            
            List<string> options = base.GetOptions();
            options.Add("Manage Borrowers");
            options.Add("Manage Employees");
            return options;
        }

        protected override bool HandleChoice(int choice)
        {
            int employeeOptionCount = base.GetOptions().Count;

            if (choice <= employeeOptionCount)
            {
                return base.HandleChoice(choice);
            }

            switch (choice - employeeOptionCount)
            {
                case 1:
                    ManageBorrowers();
                    break;
                case 2:
                    ManageEmployees();
                    break;
            }
            return true;
        }

        private void ManageBorrowers()
        {
            ManageUsersByRole(Role.Borrower);
        }

        private void ManageEmployees()
        {
            ManageUsersByRole(Role.Employee);
        }

        private void ManageUsersByRole(Role targetRole)
        {
            while (true)
            {
                Console.WriteLine($"\n--- Manage {targetRole}s ---");
                Console.WriteLine($"1. View {targetRole}s");
                Console.WriteLine($"2. Create {targetRole}");
                Console.WriteLine($"3. Update {targetRole}");
                Console.WriteLine($"4. Delete {targetRole}");
                Console.WriteLine("0. Back");

                int choice = InputValidator.ReadInt("Choice: ", 0, 4);
                if (choice == 0) break;

                switch (choice)
                {
                    case 1:
                        ViewUsers(targetRole);
                        break;
                    case 2:
                        CreateUser(targetRole);
                        break;
                    case 3:
                        UpdateUser(targetRole);
                        break;
                    case 4:
                        DeleteUser(targetRole);
                        break;
                }
            }
        }

        private void ViewUsers(Role role)
        {
            List<User> users = _admin.GetUsers(role);
            if (users.Count == 0)
            {
                Console.WriteLine($"No {role}s found.");
                return;
            }

            foreach (var u in users)
            {
                Console.WriteLine($"ID: {u.Id} | Name: {u.Name} | Age: {u.Age}");
            }
        }

        private void CreateUser(Role role)
        {
            int id = InputValidator.ReadInt("User ID: ", 1, int.MaxValue);
            string name = InputValidator.ReadText("Name: ");
            int age = InputValidator.ReadInt("Age: ", 0, 130);
            string ssn = InputValidator.ReadSsn("Social Security Number (DDMMYY-XXXX): ");

            User newUser = role switch
            {
                Role.Borrower => new Borrower(id, name, age, ssn, library),
                Role.Employee => new Employee(id, name, age, ssn, library),
                _ => throw new InvalidOperationException("Unsupported role creation.")
            };

            _admin.CreateUser(newUser);
            Console.WriteLine($"{role} '{name}' created.");
        }

        private void UpdateUser(Role role)
        {
            int id = InputValidator.ReadInt($"Enter {role} ID to update: ", 1, int.MaxValue);
            User? existing = _admin.GetUsers(role).FirstOrDefault(u => u.Id == id);

            if (existing == null)
            {
                Console.WriteLine($"{role} with ID {id} not found.");
                return;
            }

            string name = InputValidator.ReadText($"New Name (current: {existing.Name}): ");
            int age = InputValidator.ReadInt($"New Age (current: {existing.Age}): ", 0, 130);
            string ssn = InputValidator.ReadSsn("New Social Security Number (DDMMYY-XXXX): ");

            User updated = role switch
            {
                Role.Borrower => new Borrower(id, name, age, ssn, library),
                Role.Employee => new Employee(id, name, age, ssn, library),
                _ => throw new InvalidOperationException()
            };

            _admin.UpdateUser(updated);
            Console.WriteLine($"{role} {id} updated.");
        }

        private void DeleteUser(Role role)
        {
            int id = InputValidator.ReadInt($"Enter {role} ID to delete: ", 1, int.MaxValue);
            User? existing = _admin.GetUsers(role).FirstOrDefault(u => u.Id == id);

            if (existing == null)
            {
                Console.WriteLine($"{role} with ID {id} not found.");
                return;
            }

            _admin.DeleteUser(id);
            Console.WriteLine($"{role} {id} deleted.");
        }
    }
}