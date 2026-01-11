using System.ComponentModel.DataAnnotations;

namespace FormGenerator.Shared
{
    public class FormField : BaseAuditEntity
    {
        public int FormId { get; set; }
        public FormDefinition? Form { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Label { get; set; } = string.Empty;

        public FieldType Type { get; set; }

        public bool Required { get; set; }
        public bool ShowLabel { get; set; } = true;
        public bool VisibleInList { get; set; } = true;

        public int Order { get; set; }

        [StringLength(500)]
        public string? Configuration { get; set; }

        public int? GroupId { get; set; }
        public FormFieldGroup? Group { get; set; }
    }

    public enum FieldType
    {
        Text,
        Number,
        Date,
        Checkbox,
        Dropdown,
        Custom,
        CascadingDropdown,
        Checklist,
        TextArea,
        Label
    }
}
