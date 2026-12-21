using Domain.DbModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ICommentService
    {
        Task GetAllComments();
        Task GetByIdComments(Guid id);
        Task<Comment> CreateComments();
        Task UpdateCreates(Guid id, Comment comment);
        Task Deletes(Guid id);
    }
}
