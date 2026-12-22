using Application.Interfaces.Repo;
using Domain.DbModel;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {

        private readonly ApplicationDBContext _context;

        public CommentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetComment()
        {
            return await _context.Comments.ToListAsync();
        }

        public async Task<Comment> GetByIdComment(Guid id)
        {
            return await _context.Comments.FirstOrDefaultAsync(d => d.Id == id);
        }


        public async Task<Comment> CreateComment(Comment comment)
        {
            var comm = await _context.Comments.AddAsync(comment);

            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task UpdateUpdate(Guid id, Comment comment)
        {
             _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var comms = await _context.Comments.FindAsync(id);
            if (comms == null)
                return;

            _context.Comments.Remove(comms);
            await _context.SaveChangesAsync();
        }
    }
}
