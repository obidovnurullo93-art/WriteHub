using Domain.DbModel;


namespace Application.Interfaces.Repo
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>>  GetComment();
        Task<Comment> GetByIdComment(Guid id);
        Task<Comment> CreateComment(Comment comment);
        Task UpdateUpdate(Guid id, Comment comment);
        Task Delete(Guid id);
        
    }
}
