namespace FormGenerator.Shared
{
    public class AppUserRole : BaseAuditEntity
    {
        public int UserId { get; set; }
        public AppUser? User { get; set; }

        public int RoleId { get; set; }
        public AppRole? Role { get; set; }
    }
}
