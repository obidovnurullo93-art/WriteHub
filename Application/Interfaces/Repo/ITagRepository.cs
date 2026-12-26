using Domain.DbModel;

namespace Application.Interfaces.Repo
{
    public interface ITagRepository
    {
        Task<IEnumerable<Tag>> GetAllTags();
        Task<Tag?> GetTagByIdAsync(Guid id);
        Task<Tag?> GetTagByNameAsync(string name);
        Task<Tag> CreateTagAsync(Tag tag);
        Task UpdateTagAsync(Tag tag);
        Task DeleteTagAsync(Guid id);
    }
}
