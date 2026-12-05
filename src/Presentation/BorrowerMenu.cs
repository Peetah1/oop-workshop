
namespace SonderborgLibrary.UI
{
    public class BorrowerMenu : Menu
    {
        private readonly Borrower _borrower;

        public BorrowerMenu(User user, Library library) : base(user, library)
        {
            _borrower = user as Borrower ?? throw new ArgumentException("User must be a Borrower.", nameof(user));
        }

        protected override List<string> GetOptions()
        {
            return new List<string>
            {
                "List items by media type",
                "Select item and preview details",
                "Borrow a media item",
                "Rate a borrowed media item",
                "Perform media actions (Read, Watch, Play, Listen, etc.)"
            };
        }

        protected override bool HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    ListItemsByType();
                    break;
                case 2:
                    PreviewItem();
                    break;
                case 3:
                    BorrowItem();
                    break;
                case 4:
                    RateItem();
                    break;
                case 5:
                    SelectAndPerformMediaAction();
                    break;
            }
            return true;
        }

        private void ListItemsByType()
        {
            Type? selectedType = PromptMediaType();
            if (selectedType == null) return;

            List<MediaItem> items = library.GetItemsByType(selectedType);
            if (items.Count == 0)
            {
                Console.WriteLine($"No items found of type {selectedType.Name}.");
                return;
            }

            Console.WriteLine($"\n--- {selectedType.Name} Collection ---");
            foreach (var item in items)
            {
                Console.WriteLine($"[{item.Id}] {item.Title} (Rating: {item.GetAverageRating():0.0}/5)");
            }
        }

        private void PreviewItem()
        {
            if (!ShowItems(GetAllItems(), "There are no media items in the library yet.")) return;

            int id = InputValidator.ReadInt("Enter Media ID to preview: ", 1, int.MaxValue);
            MediaItem? item = library.FindItem(id);

            if (item == null)
            {
                Console.WriteLine("Media item not found.");
                return;
            }

            Console.WriteLine("\n--- Media Details ---");
            Console.WriteLine(item.GetDetails());
            Console.WriteLine($"Average Rating: {item.GetAverageRating():0.0}/5");
        }

        private void BorrowItem()
        {
            if (!ShowItems(GetAllItems(), "There are no media items in the library yet.")) return;

            int id = InputValidator.ReadInt("Enter Media ID to borrow: ", 1, int.MaxValue);
            MediaItem? item = library.FindItem(id);

            if (item == null)
            {
                Console.WriteLine("Media item not found.");
                return;
            }

            try
            {
                _borrower.Borrow(item);
                Console.WriteLine($"Successfully borrowed '{item.Title}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not borrow item: {ex.Message}");
            }
        }

        private void RateItem()
        {
            // Only list the items this borrower is allowed to rate
            List<MediaItem> borrowed = GetAllItems().Where(_borrower.HasBorrowed).ToList();
            if (!ShowItems(borrowed, "You haven't borrowed anything yet. Borrow an item before rating it.")) return;

            int id = InputValidator.ReadInt("Enter Media ID to rate: ", 1, int.MaxValue);
            MediaItem? item = library.FindItem(id);

            if (item == null)
            {
                Console.WriteLine("Media item not found.");
                return;
            }

            // FR-09: Borrowers can rate only if they have borrowed it
            if (!_borrower.HasBorrowed(item))
            {
                Console.WriteLine("You can only rate media items that you have previously borrowed.");
                return;
            }

            int score = InputValidator.ReadInt("Enter rating (1–5): ", 1, 5);
            try
            {
                _borrower.Rate(item, score);
                Console.WriteLine($"Thank you! Rated '{item.Title}' {score}/5.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Rating failed: {ex.Message}");
            }
        }

        private void SelectAndPerformMediaAction()
        {
            if (!ShowItems(GetAllItems(), "There are no media items in the library yet.")) return;

            int id = InputValidator.ReadInt("Enter Media ID: ", 1, int.MaxValue);
            MediaItem? item = library.FindItem(id);

            if (item == null)
            {
                Console.WriteLine("Media item not found.");
                return;
            }

            PerformMediaAction(item);
        }

        // Open/Closed Principle (NFR-04): Dynamically checks interfaces rather than switching on concrete types
        private void PerformMediaAction(MediaItem item)
        {
            var actions = new List<(string Label, Action Execute)>();

            if (item is IDownloadable downloadable)
                actions.Add(("Download", downloadable.Download));
            if (item is IReadable readable)
                actions.Add(("Read", readable.Read));
            if (item is IWatchable watchable)
                actions.Add(("Watch", watchable.Watch));
            if (item is IPlayable playable)
                actions.Add(("Play", playable.Play));
            if (item is IListenable listenable)
                actions.Add(("Listen", listenable.Listen));
            if (item is IExecutable executable)
                actions.Add(("Execute", executable.Execute));
            if (item is IDisplayable displayable)
                actions.Add(("Display", displayable.Display));
            if (item is ICompletable completable)
                actions.Add(($"Mark as Completed (Currently: {completable.IsCompleted})", completable.Complete));

            if (actions.Count == 0)
            {
                Console.WriteLine("No actions available for this item.");
                return;
            }

            Console.WriteLine($"\nAvailable actions for '{item.Title}':");
            for (int i = 0; i < actions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {actions[i].Label}");
            }
            Console.WriteLine("0. Cancel");

            int choice = InputValidator.ReadInt("Select action: ", 0, actions.Count);
            if (choice > 0)
            {
                actions[choice - 1].Execute.Invoke();
            }
        }

        private List<MediaItem> GetAllItems() => library.GetItemsByType(typeof(MediaItem));

        // Prints the items with their IDs. Returns false if the list is empty, so the caller can stop.
        private static bool ShowItems(List<MediaItem> items, string emptyMessage)
        {
            if (items.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return false;
            }

            Console.WriteLine("\n--- Available Media ---");
            foreach (var item in items)
            {
                Console.WriteLine($"[{item.Id}] {item.Title} ({item.GetType().Name})");
            }
            return true;
        }

        private Type? PromptMediaType()
        {
            // Discovers all concrete MediaItem subclasses dynamically (NFR-04)
            var mediaTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(MediaItem)))
                .OrderBy(t => t.Name)
                .ToList();

            Console.WriteLine("\nSelect Media Type:");
            for (int i = 0; i < mediaTypes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {mediaTypes[i].Name}");
            }
            Console.WriteLine("0. Cancel");

            int choice = InputValidator.ReadInt("Choice: ", 0, mediaTypes.Count);
            return choice == 0 ? null : mediaTypes[choice - 1];
        }
    }
}