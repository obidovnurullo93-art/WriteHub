using Domain.DbModel;


namespace Application.Interfaces.Services
{
    public interface IStateService
    {
        Task<List<Article>> GetStateAll();
        Task<List<Article>> GetAuthorAsync(Guid autorId);
        Task<Article> CreatesState(Article article);
        Task Updates(Guid id, Article article);
        Task Delete(Guid id);
    }
}
