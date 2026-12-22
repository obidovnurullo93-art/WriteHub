using Application.Interfaces.Services;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.DbModel;
using Application.Interfaces.Repo;

namespace Application.Services
{
    public class CommentService : ICommentService
    {


        private readonly ICommentRepository _repos;

        public CommentService(ICommentRepository repos)
        {
            _repos = repos;
        }

        public async Task<IEnumerable<Comment>> GetAllComments()
        {
            return await _repos.GetComment();
        }

        public async Task<Comment?> GetByIdComments(Guid id)
        {
            return await _repos.GetByIdComment(id);

        }

    }
}
