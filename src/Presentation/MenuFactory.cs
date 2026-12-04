
namespace SonderborgLibrary.UI
{
    public static class MenuFactory
    {
        public static Menu Create(User user, Library library)
        {
            return user.Role switch
            {
                Role.Borrower => new BorrowerMenu(user, library),
                Role.Employee => new EmployeeMenu(user, library),
                Role.Admin => new AdminMenu(user, library),
                _ => throw new NotSupportedException($"Unsupported role: {user.Role}")
            };
        }
    }
}