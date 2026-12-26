using Application.DTOs.Tags;
using Application.Interfaces.Repo;
using Application.Interfaces.Services;
using Domain.DbModel;

namespace Application.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _repository;

        public TagService(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Tag>> GetAllTagsAsync()
        {
            return await _repository.GetAllTags();
        }

        public async Task<Tag?> GetTagByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid tag Id", nameof(id));

            return await _repository.GetTagByIdAsync(id);
        }

        public async Task<Tag> CreateTagAsync(TagDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Tag name is required");

            var existing = await _repository.GetTagByNameAsync(dto.Name);
            if (existing != null)
                throw new InvalidOperationException("Tag with this name already exists");

            var tag = new Tag
            {
                Name = dto.Name.Trim()
            };

            return await _repository.CreateTagAsync(tag);
        }

        public async Task UpdateTagAsync(Guid id, TagDto dto)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid tag Id", nameof(id));

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Tag name is required");

            var tag = await _repository.GetTagByIdAsync(id);
            if (tag == null)
                throw new KeyNotFoundException("Tag not found");

            var duplicate = await _repository.GetTagByNameAsync(dto.Name);
            if (duplicate != null && duplicate.Id != id)
                throw new InvalidOperationException("Tag with this name already exists");

            tag.Name = dto.Name.Trim();

            await _repository.UpdateTagAsync(tag);
        }

        public async Task DeleteTagAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid tag Id", nameof(id));

            var tag = await _repository.GetTagByIdAsync(id);
            if (tag == null)
                throw new KeyNotFoundException("Tag not found");

            await _repository.DeleteTagAsync(id);
        }
    }
}
