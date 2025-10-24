using AntDemo.Core.Entities;
using AntDemo.Core.Models;
using AntDemo.Core.RepositoryContracts;
using AntDemo.Infrastructure.DbContext;
using Dapper;
using System.Text;

namespace AntDemo.Infrastructure.Repositories
{
    internal class AttachmentsRepository : IAttachmentsRepository
    {
        private readonly DapperDbContext _dbContext;

        public AttachmentsRepository(DapperDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Attachment?> AddAttachment(Attachment attachment)
        {
            attachment.AttachmentId = Guid.NewGuid();
            string query = @"INSERT INTO public.attachments
                                 (attachmentid, name, filetype, uploadedby, uploadeddatetime, version)
                                 VALUES(@AttachmentId, @Name, @FileType, @UploadedBy, @UploadDateTime, @Version)";

            using var connection = _dbContext.CreateConnection();
            int rowsAffected = await connection.ExecuteAsync(query, attachment);
            return rowsAffected > 0 ? attachment : null;
        }

        public async Task<Attachment?> GetAttachment(Guid attachmentId)
        {
            string query = @"SELECT
                                 attachmentid AS AttachmentId,
                                 name AS Name,
                                 filetype AS FileType,
                                 uploadedby AS UploadedBy,
                                 uploadeddatetime AS UploadDateTime,
                                 version AS Version
                             FROM public.attachments
                             WHERE attachmentid = @AttachmentId";

            using var connection = _dbContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Attachment>(
                query,
                new { AttachmentId = attachmentId });
        }

        public async Task<bool> DeleteAttachment(Guid attachmentId)
        {
            string query = @"DELETE FROM public.attachments WHERE attachmentid = @AttachmentId";

            using var connection = _dbContext.CreateConnection();
            int rowsAffected = await connection.ExecuteAsync(query, new { AttachmentId = attachmentId });
            return rowsAffected > 0;
        }

        public async Task<PagedResult<Attachment>> GetAttachments(
           int pageNumber,
           int pageSize,
           string? fileType,
           string? uploadedBy,
           string? sortBy,
           string? sortOrder)
        {
            var queryBuilder = new StringBuilder(@"SELECT
                                                       attachmentid AS AttachmentId,
                                                       name AS Name,
                                                       filetype AS FileType,
                                                       uploadedby AS UploadedBy,
                                                       uploadeddatetime AS UploadDateTime,
                                                       version AS Version
                                                   FROM public.attachments");
            var countQueryBuilder = new StringBuilder(@"SELECT COUNT(*) FROM public.attachments");

            var whereBuilder = new StringBuilder();
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(fileType))
            {
                whereBuilder.Append(@" AND filetype LIKE @FileType");
                parameters.Add("FileType", $"%{fileType}%");
            }

            if (!string.IsNullOrEmpty(uploadedBy))
            {
                whereBuilder.Append(@" AND uploadedby = @UploadedBy");
                parameters.Add("UploadedBy", uploadedBy);
            }

            if (whereBuilder.Length > 0)
            {
                // Remove the first " AND " and add " WHERE "
                string whereClause = " WHERE " + whereBuilder.ToString(5, whereBuilder.Length - 5);
                queryBuilder.Append(whereClause);
                countQueryBuilder.Append(whereClause);
            }

            // Whitelist sortable columns (all lowercase and unquoted)
            string sortColumn = sortBy?.ToLower() switch
            {
                "name" => "name",
                "filetype" => "filetype",
                "uploadedby" => "uploadedby",
                "uploadeddatetime" => "uploadeddatetime",
                _ => "uploadeddatetime" // Default sort
            };

            string sortDirection = sortOrder?.ToLower() == "asc" ? "ASC" : "DESC";

            queryBuilder.Append($" ORDER BY {sortColumn} {sortDirection}");

            int offset = (pageNumber - 1) * pageSize;
            queryBuilder.Append(" LIMIT @PageSize OFFSET @Offset");
            parameters.Add("PageSize", pageSize);
            parameters.Add("Offset", offset);

            using (var connection = _dbContext.CreateConnection())
            {
                var items = await connection.QueryAsync<Attachment>(queryBuilder.ToString(), parameters);
                var totalCount = await connection.ExecuteScalarAsync<int>(countQueryBuilder.ToString(), parameters);

                return new PagedResult<Attachment>
                {
                    Items = items.ToList(),
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
        }
    }
}
