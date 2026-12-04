namespace Lensora.Modules.Studios.Domain;

public static class StudioMemberRole
{
    public const string Owner = "Owner";
    public const string Manager = "Manager";
    public const string Staff = "Staff";

    public static bool IsValid(string role) =>
        role is Owner or Manager or Staff;
}
