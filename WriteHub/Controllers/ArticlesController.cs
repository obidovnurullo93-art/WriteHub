using Application.DTOs.Articles;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.DbModel;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace WriteHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticlesController : ControllerBase
    {

        private readonly IStateService _stateService;
        private readonly ILogger<ArticlesController> _logger;
        private readonly IMapper _mapper;

        public ArticlesController(IStateService stateService, ILogger<ArticlesController> logger, IMapper mapper)
        {
            _stateService = stateService;
            _logger = logger;
            _mapper = mapper;
        }


        [HttpGet]
        [Route("articles")]
        public async Task<IActionResult> GetAllState()
        {
            var articles = await _stateService.GetStateAll();
            return Ok(articles);
        }


        [HttpGet]
        [Route("article")]
        [Route("author/{authorId:guid}")]
        public async Task<IActionResult> GetAuthorsAsync(Guid autorid)
        {
            var article = await _stateService.GetAuthorAsync(autorid);
            if (article == null)
                return NotFound();

            return Ok(article);
        }


        [Authorize]
        [HttpPost]
        [Route("articles")]
        public async Task<IActionResult> CreateAsync(
         [FromBody] CreateArticleDto articleDto)
        {
            // Получаем ID авторизованного пользователя из JWT
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid user ID.");

            // Преобразуем DTO в Article
            var article = _mapper.Map<Article>(articleDto);

            // Устанавливаем ID существующего пользователя
            article.UserId = userId;

            // Сохраняем статью
            var createdArticle = await _stateService.CreatesState(article);

            if (createdArticle == null)
                return BadRequest("Article creation failed.");

            var responseDto = _mapper.Map<CreateArticleDto>(createdArticle);

            return Ok(responseDto);
        }


        [HttpPut]
        [Route("articles/{id:guid}")]
        public async Task<IActionResult> UpdateAsync(Guid id, CreateArticleDto articleDto)
        {
            var result = _mapper.Map<Article>(articleDto);
            await _stateService.Updates(id, result);
            return Ok();
        }
        


        [HttpDelete]
        [Route("articles/{id:guid}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            await _stateService.Delete(id);
            return Ok();
        }


        

    }
}
