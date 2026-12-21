using Application.Interfaces.Repo;
using Application.Interfaces.Services;
using Domain.DbModel;
using Microsoft.EntityFrameworkCore;
namespace Application.Services
{
   
    public class StateService : IStateService
    {
        private readonly IStateRepository _stateRepository;
        public StateService(IStateRepository stateRepository)
        {
            _stateRepository = stateRepository;
        }


        public async Task<List<Article>> GetStateAll()
        {
            var articles = await _stateRepository.GetAllState();

            return articles;
        }

        public async Task<List<Article>> GetAuthorAsync(Guid autorId)
        {
            var article = await _stateRepository.GetByAuthorAsync(autorId);

            
            return article;

        }

        public async Task<Article> CreatesState(Article article)
        {

            var articleS = await _stateRepository.CreateState(article);


            if (articleS == null)
                return null;

            return articleS;
        }

        public async Task Updates(Guid id, Article article)
        {
            var existingArticle = await _stateRepository.GetStateByIdAsync(id);

            if (existingArticle == null)
                throw new Exception("Article not found");


            existingArticle.Title = article.Title;
            existingArticle.Description = article.Description;

            await _stateRepository.Update(id, existingArticle);

        }


        public async Task Delete(Guid id)
        {
            var existingArticle = await _stateRepository.GetStateByIdAsync(id);

            if(existingArticle == null) 
                throw new Exception("Article not found");

            await _stateRepository.Delete(id);
        }

    }
}
