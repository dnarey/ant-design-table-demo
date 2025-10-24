using AntDemo.Core.DTOs;
using AntDemo.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace AntDemo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentsService _service;

        public AttachmentsController(IAttachmentsService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets a specific attachment by its unique ID.
        /// </summary>
        /// <param name="id">The GUID of the attachment.</param>
        /// <returns>A single attachment DTO.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AttachmentDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AttachmentDto>> GetAttachmentById(Guid id)
        {
            var attachment = await _service.GetAttachmentById(id);
            if (attachment == null)
            {
                return NotFound();
            }
            return Ok(attachment);
        }

        /// <summary>
        /// Gets a paged and filtered list of attachments.
        /// </summary>
        /// <param name="parameters">The query parameters for filtering, sorting, and pagination.</param>
        /// <returns>A list of attachment DTOs.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AttachmentDto>))]
        public async Task<ActionResult<IEnumerable<AttachmentDto>>> GetAttachments([FromQuery] AttachmentQueryParameters parameters)
        {
            var pagedResult = await _service.GetAttachments(parameters);

            Response.Headers.Append("X-Pagination-TotalCount", pagedResult.TotalCount.ToString());
            Response.Headers.Append("X-Pagination-PageNumber", pagedResult.PageNumber.ToString());
            Response.Headers.Append("X-Pagination-PageSize", pagedResult.PageSize.ToString());
            Response.Headers.Append("X-Pagination-TotalPages", pagedResult.TotalPages.ToString());

            return Ok(pagedResult.Items);
        }

        /// <summary>
        /// Creates a new attachment.
        /// </summary>
        /// <param name="request">The DTO containing information for the new attachment.</param>
        /// <returns>The newly created attachment DTO.</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(AttachmentDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttachmentDto>> CreateAttachment([FromBody] CreateAttachmentRequest request)
        {
            var newAttachment = await _service.CreateAttachment(request);
            if (newAttachment == null)
            {
                return BadRequest("Could not create attachment.");
            }

            return CreatedAtAction(nameof(GetAttachmentById), new { id = newAttachment.AttachmentId }, newAttachment);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAttachment(Guid id)
        {
            bool deleted = await _service.DeleteAttachment(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
