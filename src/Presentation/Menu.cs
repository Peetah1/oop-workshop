
namespace SonderborgLibrary.UI
{
    public abstract class Menu
    {
        protected readonly Library library;
        protected readonly User user;

        protected Menu(User user, Library library)
        {
            this.user = user ?? throw new ArgumentNullException(nameof(user));
            this.library = library ?? throw new ArgumentNullException(nameof(library));
        }

        public void Show()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine($"\n--- {user.Role} Menu ({user.Name}) ---");
                List<string> options = GetOptions();

                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }
                Console.WriteLine("0. Logout / Switch Role");

                int choice = InputValidator.ReadMenuChoice(options.Count);
                if (choice == 0)
                {
                    running = false;
                }
                else
                {
                    running = HandleChoice(choice);
                }
            }
        }

        protected abstract List<string> GetOptions();
        protected abstract bool HandleChoice(int choice);
    }
}