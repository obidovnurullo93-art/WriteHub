using Application.Interfaces.Services;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.DbModel;

namespace Application.Services
{
    public class CommentService : ICommentService
    {

        private readonly ApplicationDBContext _context; 

        public CommentService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task GetAllComments()
        {
             await _context.Comments.ToListAsync(); 
        }  

        public async Task GetByIdComments(int id)
        {
            await _context.Comments.FirstOrDefault(u => u.Id == id);

        }

    }
}
