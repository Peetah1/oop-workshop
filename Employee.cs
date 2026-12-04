namespace SonderborgLibrary;

public class Employee : User
{
    // protected so that Admin (which extends Employee) can use the same library.
    protected readonly Library library;

    public Employee(int id, string name, int age, string socialSecurityNumber, Library library)
        : base(id, name, age, socialSecurityNumber)
    {
        this.library = library ?? throw new ArgumentNullException(nameof(library));
    }

    public override Role Role => Role.Employee;

    public void AddMedia(MediaItem item) => library.AddItem(item);

    public void RemoveMedia(int mediaId)
    {
        if (!library.RemoveItem(mediaId))
            throw new KeyNotFoundException($"No media item with id {mediaId}.");
    }
}
