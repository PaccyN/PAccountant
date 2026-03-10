namespace Application.Interfaces
{
    public interface IUserContext
    {
        int? Id { get; }
        string? UserName { get; }
        string? Email { get; }
        bool IsAuthenticated { get; }
        string Initials { get; }
    }
}