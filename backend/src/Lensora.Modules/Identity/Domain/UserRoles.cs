namespace Lensora.Modules.Identity.Domain;

public static class UserRoles
{
    public const string Customer = "Customer";
    public const string StudioOwner = "StudioOwner";
    public const string StudioManager = "StudioManager";
    public const string StudioMember = "StudioMember";
    public const string PlatformAdmin = "PlatformAdmin";

    public static bool IsValid(string role) =>
        role is Customer or StudioOwner or StudioManager or StudioMember or PlatformAdmin;
}
