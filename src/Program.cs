namespace SonderborgLibrary.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var library = new Library();
            var ui = new ConsoleUI(library);
            ui.Run();
        }
    }
}
