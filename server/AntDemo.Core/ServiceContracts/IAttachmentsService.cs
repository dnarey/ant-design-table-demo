using AntDemo.Core.DTOs;
using AntDemo.Core.Models;

namespace AntDemo.Core.ServiceContracts
{
    public interface IAttachmentsService
    {
        Task<AttachmentDto?> CreateAttachment(CreateAttachmentRequest request);
        Task<AttachmentDto?> GetAttachmentById(Guid attachmentId);
        Task<bool> DeleteAttachment(Guid attachmentId);
        Task<PagedResult<AttachmentDto>> GetAttachments(AttachmentQueryParameters parameters);
    }
}
