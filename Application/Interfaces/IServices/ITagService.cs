using Application.DTOs.Tags;
using Domain.DbModel;

namespace Application.Interfaces.Services
{
    public interface ITagService
    {
        Task<IEnumerable<Tag>> GetAllTagsAsync();
        Task<Tag?> GetTagByIdAsync(Guid id);
        Task<Tag> CreateTagAsync(TagDto dto);
        Task UpdateTagAsync(Guid id, TagDto dto);
        Task DeleteTagAsync(Guid id);
    }
}
