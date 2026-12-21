using Domain.DbModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repo
{
    public interface ICommentRepository
    {
        Task GetComment();
        Task GetByIdComment();
        Task<Comment> CreateComment(Comment comment);
        Task Update(Guid id, Comment comment);
        Task Delete(Guid id);
        
    }
}
