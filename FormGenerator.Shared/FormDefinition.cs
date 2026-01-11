using System.ComponentModel.DataAnnotations;

namespace FormGenerator.Shared
{
    public class FormDefinition : BaseAuditEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public List<FormField> Fields { get; set; } = new();
        public List<FormFieldGroup> Groups { get; set; } = new();
    }
}
