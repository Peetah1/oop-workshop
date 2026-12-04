namespace SonderborgLibrary;

public class Library
{
    private readonly List<MediaItem> items = new();
    private readonly List<User> users = new();
    private readonly List<Loan> loans = new();

    // ---------- Media ----------

    public void AddItem(MediaItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        if (FindItem(item.Id) != null)
            throw new ArgumentException($"A media item with id {item.Id} already exists.", nameof(item));

        items.Add(item);
    }

    public bool RemoveItem(int id)
    {
        var item = FindItem(id);
        return item != null && items.Remove(item);
    }

    public MediaItem? FindItem(int id) => items.FirstOrDefault(i => i.Id == id);

    // Matches the exact type, subclasses and interfaces, e.g. typeof(Movie) or typeof(IPlayable).
    public List<MediaItem> GetItemsByType(Type mediaType)
    {
        if (mediaType == null)
            throw new ArgumentNullException(nameof(mediaType));

        return items.Where(i => mediaType.IsInstanceOfType(i)).ToList();
    }

    // ---------- Users ----------

    public void AddUser(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));
        if (users.Any(u => u.Id == user.Id))
            throw new ArgumentException($"A user with id {user.Id} already exists.", nameof(user));

        users.Add(user);
    }

    // Replaces the stored user that has the same id.
    public void UpdateUser(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        int index = users.FindIndex(u => u.Id == user.Id);
        if (index < 0)
            throw new KeyNotFoundException($"No user with id {user.Id}.");

        users[index] = user;
    }

    public bool RemoveUser(int id) => users.RemoveAll(u => u.Id == id) > 0;

    public List<User> GetUsersByRole(Role role) => users.Where(u => u.Role == role).ToList();

    // ---------- Loans ----------

    public void RegisterLoan(Loan loan)
    {
        if (loan == null)
            throw new ArgumentNullException(nameof(loan));
        if (FindItem(loan.Item.Id) == null)
            throw new InvalidOperationException("That item is not part of the library collection.");

        loans.Add(loan);
    }

    // Compared by id, so it still works after a user has been replaced via UpdateUser.
    public bool HasBorrowed(Borrower b, MediaItem item)
    {
        if (b == null)
            throw new ArgumentNullException(nameof(b));
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        return loans.Any(l => l.Borrower.Id == b.Id && l.Item.Id == item.Id);
    }
}
