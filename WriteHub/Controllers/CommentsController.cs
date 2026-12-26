using Application.DTOs.Comments;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.DbModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Xml.Linq;

namespace WriteHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
        {
        private readonly ICommentService _service;


        private readonly IMapper _mapper;

        public CommentsController(ICommentService service, IMapper mapper)
        {
            _mapper = mapper;
            _service = service;
        }

        [HttpGet]
        [Route("/api/comments")]
        public async Task<IActionResult> GetAllComment()
        {
            var servie = await _service.GetAllComments();

            return Ok(servie);
        }

        [HttpGet("/api/comments/{id}")]
        public async Task<IActionResult> GetByIdComment(Guid id)
        {
            var result = await _service.GetByIdComments(id);
            if (result == null)
                return NotFound();


            return Ok(result);
        }


        [HttpPost]
        [Route("/api/comments")]
        public async Task<IActionResult> CreateComment([FromBody] CommentDTO commentdto)
        {

            var result = await _service.CreateComments(commentdto);
            return CreatedAtAction(nameof(GetByIdComment), new { id = result.Id }, result);

        }
        
    
        [HttpPut]
        [Route("/api/comments/{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] UpdateDTO comment)
        {
            var result = _mapper.Map<Comment>(comment);
            await _service.UpdateCreates(id, result);
            return NoContent();    
        }


        [HttpDelete]
        [Route("/api/comments/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.Deletes(id);
            return NoContent();
        }  
         
    
    }
}
