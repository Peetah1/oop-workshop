namespace SonderborgLibrary;

// FR-18: an Admin has all Employee rights, so it inherits from Employee.
public class Admin : Employee
{
    public Admin(int id, string name, int age, string socialSecurityNumber, Library library)
        : base(id, name, age, socialSecurityNumber, library)
    {
    }

    public override Role Role => Role.Admin;

    public void CreateUser(User user) => library.AddUser(user);

    public void UpdateUser(User user) => library.UpdateUser(user);

    public void DeleteUser(int userId)
    {
        if (!library.RemoveUser(userId))
            throw new KeyNotFoundException($"No user with id {userId}.");
    }

    public List<User> GetUsers(Role role) => library.GetUsersByRole(role);
}
