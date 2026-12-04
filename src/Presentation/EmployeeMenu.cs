

namespace SonderborgLibrary.UI
{
    public class EmployeeMenu : Menu
    {
        protected readonly Employee employee;

        public EmployeeMenu(User user, Library library) : base(user, library)
        {
            employee = user as Employee ?? throw new ArgumentException("User must be an Employee or Admin.", nameof(user));
        }

        protected override List<string> GetOptions()
        {
            return new List<string>
            {
                "Add media item",
                "Remove media item"
            };
        }

        protected override bool HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    AddMediaItem();
                    break;
                case 2:
                    RemoveMediaItem();
                    break;
            }
            return true;
        }

        protected void AddMediaItem()
        {
            Console.WriteLine("\nSelect media type to add:");
            Console.WriteLine("1. E-Book");
            Console.WriteLine("2. Movie");
            Console.WriteLine("3. Song");
            Console.WriteLine("4. Video Game");
            Console.WriteLine("5. App");
            Console.WriteLine("6. Podcast");
            Console.WriteLine("7. Image");
            Console.WriteLine("0. Cancel");

            int typeChoice = InputValidator.ReadInt("Choice: ", 0, 7);
            if (typeChoice == 0) return;

            int id = InputValidator.ReadInt("Media ID: ", 1, int.MaxValue);
            string title = InputValidator.ReadText("Title: ");

            MediaItem newItem = typeChoice switch
            {
                1 => CreateEBook(id, title),
                2 => CreateMovie(id, title),
                3 => CreateSong(id, title),
                4 => CreateVideoGame(id, title),
                5 => CreateApp(id, title),
                6 => CreatePodcast(id, title),
                7 => CreateImage(id, title),
                _ => throw new InvalidOperationException()
            };

            employee.AddMedia(newItem);
            Console.WriteLine($"'{title}' added to the library collection.");
        }

        protected void RemoveMediaItem()
        {
            int id = InputValidator.ReadInt("Enter Media ID to remove: ", 1, int.MaxValue);
            if (library.FindItem(id) == null)
            {
                Console.WriteLine("Media item not found.");
                return;
            }

            employee.RemoveMedia(id);
            Console.WriteLine($"Media item {id} removed.");
        }

        private EBook CreateEBook(int id, string title)
        {
            string author = InputValidator.ReadText("Author: ");
            string language = InputValidator.ReadText("Language: ");
            int pages = InputValidator.ReadInt("Number of pages: ", 1, 100000);
            int year = InputValidator.ReadInt("Year of publication: ", 1400, DateTime.Now.Year);
            string isbn = InputValidator.ReadText("ISBN: ");
            return new EBook(id, title, author, language, pages, year, isbn);
        }

        private Movie CreateMovie(int id, string title)
        {
            string director = InputValidator.ReadText("Director: ");
            List<string> genres = ReadCsvList("Genres (comma-separated): ");
            int year = InputValidator.ReadInt("Release year: ", 1888, DateTime.Now.Year);
            string language = InputValidator.ReadText("Language: ");
            int minutes = InputValidator.ReadInt("Duration (in minutes): ", 1, 1000);
            return new Movie(id, title, director, genres, year, language, TimeSpan.FromMinutes(minutes));
        }

        private Song CreateSong(int id, string title)
        {
            string composer = InputValidator.ReadText("Composer: ");
            string singer = InputValidator.ReadText("Singer: ");
            string genre = InputValidator.ReadText("Genre: ");
            string fileType = InputValidator.ReadText("File type (e.g., MP3, FLAC): ");
            int seconds = InputValidator.ReadInt("Duration (in seconds): ", 1, 36000);
            string language = InputValidator.ReadText("Language: ");
            return new Song(id, title, composer, singer, genre, fileType, TimeSpan.FromSeconds(seconds), language);
        }

        private VideoGame CreateVideoGame(int id, string title)
        {
            string genre = InputValidator.ReadText("Genre: ");
            string publisher = InputValidator.ReadText("Publisher: ");
            int year = InputValidator.ReadInt("Release year: ", 1950, DateTime.Now.Year);
            List<string> platforms = ReadCsvList("Supported platforms (comma-separated): ");
            return new VideoGame(id, title, genre, publisher, year, platforms);
        }

        private App CreateApp(int id, string title)
        {
            string version = InputValidator.ReadText("Version: ");
            string publisher = InputValidator.ReadText("Publisher: ");
            List<string> platforms = ReadCsvList("Supported platforms (comma-separated): ");
            double sizeMb = InputValidator.ReadInt("File size (MB): ", 1, 1000000);
            return new App(id, title, version, publisher, platforms, sizeMb);
        }

        private Podcast CreatePodcast(int id, string title)
        {
            int year = InputValidator.ReadInt("Release year: ", 2000, DateTime.Now.Year);
            List<string> hosts = ReadCsvList("Hosts (comma-separated): ");
            List<string> guests = ReadCsvList("Guests (comma-separated, or 'None'): ");
            int episode = InputValidator.ReadInt("Episode number: ", 1, 100000);
            string language = InputValidator.ReadText("Language: ");
            return new Podcast(id, title, year, hosts, guests, episode, language);
        }

        private Image CreateImage(int id, string title)
        {
            string resolution = InputValidator.ReadText("Resolution (e.g., 1920x1080): ");
            string format = InputValidator.ReadText("File format (e.g., PNG, JPEG): ");
            double sizeMb = InputValidator.ReadInt("File size (MB): ", 1, 100000);
            DateTime dateTaken = InputValidator.ReadDate("Date taken (yyyy-MM-dd): ");
            return new Image(id, title, resolution, format, sizeMb, dateTaken);
        }

        private static List<string> ReadCsvList(string prompt)
        {
            return InputValidator.ReadText(prompt)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();
        }
    }
}