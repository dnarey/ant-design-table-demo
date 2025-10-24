using AntDemo.Core.Entities;
using AntDemo.Core.Models;

namespace AntDemo.Core.RepositoryContracts
{
    public interface IAttachmentsRepository
    {
        Task<Attachment?> AddAttachment(Attachment attachment);
        Task<Attachment?> GetAttachment(Guid attachmentId);
        Task<bool> DeleteAttachment(Guid attachmentId);
        Task<PagedResult<Attachment>> GetAttachments(
           int pageNumber,
           int pageSize,
           string? fileType,
           string? uploadedBy,
           string? sortBy,
           string? sortOrder
       );
    }
}
