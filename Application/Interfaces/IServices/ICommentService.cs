using Application.DTOs.Comments;
using Domain.DbModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ICommentService
    {
        Task<IEnumerable<Comment>> GetAllComments();
        Task<Comment> GetByIdComments(Guid id);
        Task<Comment> CreateComments(CommentDTO dto);
        Task UpdateCreates(Guid id, Comment comment);
        Task Deletes(Guid id);
    }
}
