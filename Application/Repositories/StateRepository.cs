using Application.Interfaces.Repo;
using Domain.DbModel;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace Infrastructure.Repositories
{
    public class StateRepository : IStateRepository
    {

        private readonly ApplicationDBContext _context;

        public StateRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Article>> GetAllState()
        {
            return await _context.Articles.ToListAsync();
        } 

        public async Task<List<Article>> GetByAuthorAsync(Guid authorId)
        {
            var articles = await _context.Articles.Where(v => v.UserId == authorId).ToListAsync();

            return articles;
        }

        public async Task<bool> ArticleExists(Guid articleId)
        {
            return await _context.Articles.AnyAsync(a => a.Id == articleId);
        }


        public async Task<Article> GetStateByIdAsync(Guid id)
        {
            var articlestate = await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);

            return articlestate;
        }

        public async Task<Article> CreateState(Article article)
        {
            var articles = await _context.Articles.AddAsync(article);


            await _context.SaveChangesAsync();
            return article;

        }

        public async Task Update(Guid id, Article article)
        {

            _context.Articles.Update(article);

            await _context.SaveChangesAsync();

        }
            

        public async Task Delete(Guid id)
        {
            var articl = await _context.Articles.FindAsync(id);

            if (articl == null)
                return;
            _context.Articles.Remove(articl);

            await _context.SaveChangesAsync();
        }
    }
}
