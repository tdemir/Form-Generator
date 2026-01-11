using System.ComponentModel.DataAnnotations;

namespace FormGenerator.Shared
{
    public class AppRole : BaseAuditEntity
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
