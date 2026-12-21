using Application.DTOs.Articles;
using Application.DTOs.Users;
using AutoMapper;
using Domain.DbModel;

namespace WriteHub
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResponseDto>();
            CreateMap<RegisterUserDto, User>();

            // Создание статьи
            CreateMap<CreateArticleDto, Article>();

            // Ответ со статьёй
            CreateMap<Article, CreateArticleDto>();
        }
    }
}