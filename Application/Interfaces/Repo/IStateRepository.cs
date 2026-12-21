using Domain.DbModel;

public interface IStateRepository
{
    Task<List<Article>> GetAllState();

    Task<List<Article>> GetByAuthorAsync(Guid authorId);

    Task<Article?> GetStateByIdAsync(Guid id);

    Task<Article> CreateState(Article article);

    Task Update(Guid id, Article article);

    Task Delete(Guid id);
}