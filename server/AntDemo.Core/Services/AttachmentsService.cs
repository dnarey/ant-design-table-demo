using AntDemo.Core.DTOs;
using AntDemo.Core.Entities;
using AntDemo.Core.Models;
using AntDemo.Core.RepositoryContracts;
using AntDemo.Core.ServiceContracts;

namespace AntDemo.Core.Services
{
    public class AttachmentsService : IAttachmentsService
    {
        private readonly IAttachmentsRepository _repository;

        public AttachmentsService(IAttachmentsRepository repository)
        {
            _repository = repository;
        }

        public async Task<AttachmentDto?> CreateAttachment(CreateAttachmentRequest request)
        {
            var attachment = new Attachment
            {
                Name = request.Name,
                FileType = request.FileType,
                UploadedBy = request.UploadedBy, // In a real app, you might get this from HttpContext
                UploadDateTime = DateTime.UtcNow,
                Version = 1
            };

            var newAttachment = await _repository.AddAttachment(attachment);
            if (newAttachment == null)
            {
                return null;
            }

            // Map to DTO
            return new AttachmentDto
            {
                AttachmentId = newAttachment.AttachmentId,
                Name = newAttachment.Name,
                FileType = newAttachment.FileType,
                UploadedBy = newAttachment.UploadedBy,
                UploadDateTime = newAttachment.UploadDateTime
            };
        }

        public async Task<AttachmentDto?> GetAttachmentById(Guid attachmentId)
        {
            var attachment = await _repository.GetAttachment(attachmentId);
            if (attachment == null)
            {
                return null;
            }

            // Map Entity to DTO
            return new AttachmentDto
            {
                AttachmentId = attachment.AttachmentId,
                Name = attachment.Name,
                FileType = attachment.FileType,
                UploadedBy = attachment.UploadedBy,
                UploadDateTime = attachment.UploadDateTime,
                Version = attachment.Version
            };
        }

        public async Task<bool> DeleteAttachment(Guid attachmentId)
        {
            return await _repository.DeleteAttachment(attachmentId);
        }

        public async Task<PagedResult<AttachmentDto>> GetAttachments(AttachmentQueryParameters parameters)
        {
            // 1. Get paged entities from the repository
            var pagedResult = await _repository.GetAttachments(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.FileType,
                parameters.UploadedBy,
                parameters.SortBy,
                parameters.SortOrder
            );

            // 2. Map the list of entities to a list of DTOs
            var dtos = pagedResult.Items.Select(attachment => new AttachmentDto
            {
                AttachmentId = attachment.AttachmentId,
                Name = attachment.Name,
                FileType = attachment.FileType,
                UploadedBy = attachment.UploadedBy,
                UploadDateTime = attachment.UploadDateTime,
                Version = attachment.Version
            }).ToList();

            // 3. Return a new PagedResult containing the DTOs and pagination info
            //    Use the default parameterless constructor and an object initializer
            var resultDto = new PagedResult<AttachmentDto>
            {
                Items = dtos,
                TotalCount = pagedResult.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };

            return resultDto;
        }
    }
}
