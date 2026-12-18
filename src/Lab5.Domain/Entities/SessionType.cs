namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Entities;

public abstract record SessionType
{
    private SessionType() { }

    public sealed record UserType : SessionType
    {
        public override string ToString()
        {
            return "User";
        }
    }

    public sealed record AdminType : SessionType
    {
        public override string ToString()
        {
            return "Admin";
        }
    }

    public static SessionType User { get; } = new UserType();

    public static SessionType Admin { get; } = new AdminType();
}