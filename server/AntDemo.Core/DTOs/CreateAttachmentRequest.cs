using System.ComponentModel.DataAnnotations;

namespace AntDemo.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for creating a new attachment.
    /// </summary>
    public class CreateAttachmentRequest
    {
        [Required]
        [StringLength(255)]
        public string? Name { get; set; }

        [StringLength(50)]
        public string? FileType { get; set; }

        [Required]
        [StringLength(255)]
        public string? UploadedBy { get; set; }
    }
}
