using Application.DTOs.Comments;
using Application.Interfaces.Repo;
using Application.Interfaces.Services;
using Domain.DbModel;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CommentService : ICommentService
    {


        private readonly ICommentRepository _repos;
        private readonly IStateRepository _state;   

        public CommentService(ICommentRepository repos, IStateRepository state)
        {
            _repos = repos;
            _state = state;
        }

        public async Task<IEnumerable<Comment>> GetAllComments()
        {
            return await _repos.GetComment();
        }

        public async Task<Comment?> GetByIdComments(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Invalid comment Id", nameof(id));
            return await _repos.GetByIdComment(id);

        }



        public async Task<Comment> CreateComments(CommentDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException("Comment text id required");


          if (string.IsNullOrWhiteSpace(dto.Text))
                throw new ArgumentException("Comment text is required");


            if (dto.ArticleId == Guid.Empty)
                throw new ArgumentException("Article is required");

          
            var exists = await _state.ArticleExists(dto.ArticleId);

            if (!exists)
                throw new KeyNotFoundException("article not found");

            var comment = new Comment
            {
                Text = dto.Text,
                ArticleId = dto.ArticleId,
                UserId = dto.UserId,
                CreateAt = DateTime.UtcNow
            };

            return await _repos.CreateComment(comment);


        }



        public  async Task UpdateCreates(Guid id, Comment comment)
        {

            if (id == Guid.Empty)
                throw new ArgumentException("Invelid comment ID");

            if (string.IsNullOrEmpty(comment.Text))
                throw new ArgumentNullException("comment text is required");


            if (comment == null)
                throw new ArgumentNullException(nameof(comment));


            var comm = await _repos.GetByIdComment(id);
            if (comm == null)
                throw new KeyNotFoundException("Comment not found");

            comm.Text = comment.Text;

            await _repos.UpdateReposiroty(comm);

        }



        public async Task Deletes(Guid id)
        {
            var comm = await _repos.GetByIdComment(id);

            if (comm == null)
                throw new ArgumentException("Not comment");

            await _repos.Delete(id);
         }

    }
}
