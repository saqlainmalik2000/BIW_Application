using BIW_Application.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace BIW_Application.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public AccountController(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _userService.ValidateCredentials(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials");
                return View(model);
            }

            var tokens = _tokenService.GenerateTokens(user.Username);

            // set cookies
            Response.Cookies.Append("access_token", tokens.AccessToken, new CookieOptions { HttpOnly = true, Expires = tokens.AccessTokenExpiry });
            Response.Cookies.Append("refresh_token", tokens.RefreshToken, new CookieOptions { HttpOnly = true, Expires = tokens.RefreshTokenExpiry });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            var ok = _userService.Register(model.Email, model.Password);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "User already exists");
                return View(model);
            }

            var tokens = _tokenService.GenerateTokens(model.Email);
            Response.Cookies.Append("access_token", tokens.AccessToken, new CookieOptions { HttpOnly = true, Expires = tokens.AccessTokenExpiry });
            Response.Cookies.Append("refresh_token", tokens.RefreshToken, new CookieOptions { HttpOnly = true, Expires = tokens.RefreshTokenExpiry });

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Refresh([FromBody] RefreshRequest request)
        {
            var refreshToken = request?.RefreshToken ?? Request.Cookies["refresh_token"];
            if (string.IsNullOrEmpty(refreshToken)) return BadRequest(new { error = "No refresh token provided" });

            // find user by refresh token
            var user = _userService.GetByRefreshToken(refreshToken);
            if (user == null) return Unauthorized();

            if (!_userService.ValidateRefreshToken(user.Username, refreshToken)) return Unauthorized();

            var tokens = _tokenService.GenerateTokens(user.Username);
            Response.Cookies.Append("access_token", tokens.AccessToken, new CookieOptions { HttpOnly = true, Expires = tokens.AccessTokenExpiry });
            Response.Cookies.Append("refresh_token", tokens.RefreshToken, new CookieOptions { HttpOnly = true, Expires = tokens.RefreshTokenExpiry });

            return Ok(tokens);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var username = User.Identity?.Name;
                if (!string.IsNullOrEmpty(username))
                {
                    _userService.RemoveRefreshToken(username);
                }
            }

            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");

            return RedirectToAction("Login");
        }

    }
}
