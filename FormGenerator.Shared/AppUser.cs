using System.ComponentModel.DataAnnotations;

namespace FormGenerator.Shared
{
    public class AppUser : BaseAuditEntity
    {
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public List<AppUserRole> UserRoles { get; set; } = new();

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string SecurityStamp { get; set; } = Guid.NewGuid().ToString();
        public bool IsActive { get; set; } = true;
    }
}
