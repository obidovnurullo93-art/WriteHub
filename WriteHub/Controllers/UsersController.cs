using Application.DTOs.Users;
using AutoMapper;
using Domain.DbModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace WriteHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {

        private readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _singInManager;

        public UsersController(IMapper mapper, UserManager<User> userManager, SignInManager<User> singInManager)
        {
            _mapper = mapper;
            _userManager = userManager;
            _singInManager = singInManager;
        }





        /// <summary>
        /// Register
        /// </summary>
        /// <param name="dtoUser"></param>
        /// <returns></returns>
        [Route("Register")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserDto dtoUser)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var users = _mapper.Map<User>(dtoUser);

            users.UserName = dtoUser.Email;

            var result = await _userManager.CreateAsync(users, dtoUser.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);

            }

            await _singInManager.SignInAsync(users, isPersistent: false);

            return Ok("Пользователь успешно зарегистрирован");

        }





        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LogginDto dtoUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var users = await _userManager.FindByEmailAsync(dtoUser.Email);

            if (users == null || string.IsNullOrEmpty(users.UserName))
            {
                ModelState.AddModelError(string.Empty, "User not found.");
                return BadRequest(ModelState);
            }


            var result = await _singInManager.PasswordSignInAsync(users.UserName, dtoUser.Password, dtoUser.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)   
            {
               return Ok("Вы успешно вошли в систему");
            }
            return Unauthorized("Неправильный email и (или) пароль");
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = _mapper.Map<List<UserResponseDto>>(users);

            return Ok(result);


        }


        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if(user == null)
            {
                return NotFound("Пользователь не найден");
            }

            var result = _mapper.Map<UserResponseDto>(user);
            return Ok(result);
        }


        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateUser(Guid id, UpdateUserDto dtoUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByIdAsync(id.ToString());


            if(user == null)
            {
                return NotFound("Пользователь не найден");
            }


            user.FirstName = dtoUser.FirstName;
            user.LastName = dtoUser.LastName;
            user.Email = dtoUser.Email;
            user.UserName = dtoUser.Email;


            var result = await _userManager.UpdateAsync(user);
            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Пользователь успешно обновлён");
        }



        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if(user == null)
            {
                return NotFound("Пользователь не найден");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
     
            return Ok("Пользователь успешно удалён");
        }
    }
}
