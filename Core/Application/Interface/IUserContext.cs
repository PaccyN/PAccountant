namespace Application.Interfaces
{
    public interface IUserContext
    {
        int? Id { get; }
        bool IsAuthenticated { get; }
        string Email { get; }

        string FullName { get; }
        string Initials { get; }
    }
}