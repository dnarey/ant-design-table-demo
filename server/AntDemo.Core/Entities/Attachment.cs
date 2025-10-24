namespace AntDemo.Core.Entities
{
    public class Attachment
    {
        public Guid AttachmentId { get; set; }
        public string? Name { get; set; }
        public string? FileType { get; set; }
        public string? UploadedBy { get; set; }
        public DateTime UploadDateTime { get; set; }
        public int Version { get; set; }
    }
}
