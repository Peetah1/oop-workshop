namespace SonderborgLibrary;

public abstract class User
{
    private readonly int id;
    private readonly string name;
    private readonly int age;
    private readonly string socialSecurityNumber;

    protected User(int id, string name, int age, string socialSecurityNumber)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be positive.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (age < 0 || age > 130)
            throw new ArgumentOutOfRangeException(nameof(age), "Age must be between 0 and 130.");
        if (string.IsNullOrWhiteSpace(socialSecurityNumber))
            throw new ArgumentException("Social security number cannot be empty.", nameof(socialSecurityNumber));

        this.id = id;
        this.name = name.Trim();
        this.age = age;
        this.socialSecurityNumber = socialSecurityNumber.Trim();
    }

    public int Id => id;
    public string Name => name;
    public int Age => age;

    // Each subclass decides its own role (abstract in the diagram).
    public abstract Role Role { get; }

    // NFR-07: the SSN is only kept for identification and is never exposed as a property.
    public bool MatchesSsn(string ssn) => socialSecurityNumber == ssn?.Trim();

    public override string ToString() => $"{Name} (id {Id}, age {Age}, {Role})";
}
