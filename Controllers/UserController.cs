using AuthorizationApplication.DTOs;
using DishFirstKT.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthorizationApplication.Controllers
{
    [Route("api/account")]
    [ApiController]
    
        
        public class UserController : ControllerBase
        {
            private readonly IUserService _userService;
            public UserController(IUserService userService)
            {
                _userService = userService;
            }
            [HttpPost("register")]
            public async Task<ActionResult<LoginResponseDto>> RegisterUser([FromBody] RegisterRequestDto registerRequestDto)
            {
                try
                {
                    var token = await _userService.Register(registerRequestDto);
                    Response.Cookies.Append("cookie", token);
                    var response = new LoginResponseDto { Token = token };
                    return StatusCode(201, response);
                }
                catch (Exception ex) when (ex.Message == "EMAIL_EXISTS")
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Message = "Пользователь с таким email уже существует",
                        Code = ex.Message,
                        Details = "Email уже используется другим пользователем"
                    });
                }
                catch
                {
                    return StatusCode(500, new ErrorResponseDto { Message = "Внутренняя ошибка сервера", Code = "500" });
                }


            }

            [HttpPost("login")]
            public async Task<ActionResult<LoginResponseDto>> LoginUser([FromBody] LoginRequestDto loginRequestDto)
            {

                try
                {
                    var token = await _userService.Login(loginRequestDto);
                    Response.Cookies.Append("cookie", token);
                    var response = new LoginResponseDto { Token = token };
                    return StatusCode(200, response);
                }
                catch (Exception ex) when (ex.Message == "INVALID_CREDENTIALS")
                {
                    return Unauthorized(new ErrorResponseDto
                    {
                        Message = "Неверные учетные данные",
                        Code = ex.Message,
                        Details = "Email или пароль указаны неверно"
                    });
                }
                catch
                {
                    return StatusCode(500);
                }

            }
        }
    }

