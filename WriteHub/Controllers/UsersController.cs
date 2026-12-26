using Application.DTOs.Users;
using AutoMapper;
using Domain.DbModel;
using Domain.Identity;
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
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        public UsersController(IMapper mapper, UserManager<User> userManager, SignInManager<User> singInManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            _mapper = mapper;
            _userManager = userManager;
            _singInManager = singInManager;
            _roleManager = roleManager;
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

            if (!await _roleManager.RoleExistsAsync(RoleNames.User))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(RoleNames.User));
            }

            var roleResult = await _userManager.AddToRoleAsync(users, RoleNames.User);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(users);
                return BadRequest(roleResult.Errors);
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

            // 1-2. Находим пользователя по email
            var user = await _userManager.FindByEmailAsync(dtoUser.Email);

            if (user == null || string.IsNullOrEmpty(user.UserName))
            {
                return Unauthorized("Неправильный email и (или) пароль");
            }

            // Проверяем пароль и выполняем вход.
            // Роли пользователя добавляются в Claims автоматически через
            // UserClaimsPrincipalFactory<User, IdentityRole<Guid>>, зарегистрированный AddIdentity<User, IdentityRole<Guid>>().
            var result = await _singInManager.PasswordSignInAsync(user.UserName, dtoUser.Password, dtoUser.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Unauthorized("Неправильный email и (или) пароль");
            }

            // 3. Получаем роли пользователя из базы данных (а не доверяем клиенту)
            var roles = await _userManager.GetRolesAsync(user);

            var response = _mapper.Map<UserResponseDto>(user);
            response.Roles = roles.ToList();

            return Ok(response);
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserResponseDto>();

            foreach (var user in users)
            {
                var dto = _mapper.Map<UserResponseDto>(user);
                dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                result.Add(dto);
            }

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
            result.Roles = (await _userManager.GetRolesAsync(user)).ToList();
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
