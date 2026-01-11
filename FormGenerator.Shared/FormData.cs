using System.ComponentModel.DataAnnotations;

namespace FormGenerator.Shared
{
    public class FormData : BaseAuditEntity
    {
        public int FormId { get; set; }
        public FormDefinition? Form { get; set; }

        [Required]
        public string JsonData { get; set; } = "{}";
    }
}
