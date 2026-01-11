using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FormGenerator.Shared
{
    public class FormFieldGroup : BaseAuditEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public int Order { get; set; }

        public bool ShowTitle { get; set; } = true;
        public bool ShowBorder { get; set; } = true;

        public int FormId { get; set; }
        [JsonIgnore]
        public FormDefinition? Form { get; set; }

        // Navigation property for fields in this group
        public List<FormField> Fields { get; set; } = new();
    }
}
