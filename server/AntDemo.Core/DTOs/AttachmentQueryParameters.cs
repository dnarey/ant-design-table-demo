namespace AntDemo.Core.DTOs
{
    public class AttachmentQueryParameters
    {
        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Filtering
        public string? FileType { get; set; }
        public string? UploadedBy { get; set; }

        // Sorting
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; }
    }
}
