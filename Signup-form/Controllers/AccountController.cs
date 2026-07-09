
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Signup_form.DTOs;
using Signup_form.Exceptions;
using Signup_form.Services.Interfaces;
using Signup_form.Settings;
using Signup_form.ViewModels;

namespace Signup_form.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly ITokenService _tokenService;
        private readonly JwtConfig _jwtConfig;
        public AccountController(IUserService userService, IRefreshTokenService refreshTokenService, ITokenService tokenService, IOptions<JwtConfig> options)
        {
            _userService = userService;
            _refreshTokenService = refreshTokenService;
            _tokenService = tokenService;
            _jwtConfig = options.Value;
        }

        // Helper method
        private CookieOptions CreateCookieOptions(DateTime expires)
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            };
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = new CreateUserRequest
            {
                Name = model.Name,
                Email = model.Email,
                Password = model.Password
            };

            try
            {
                await _userService.RegisterUserAsync(request);
                return RedirectToAction(nameof(Login));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (DatabaseOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = new LoginRequestDTO
            {
                Email = model.Email,
                Password = model.Password
            };

            try
            {
                var user = await _userService.LoginAsync(request);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    return View(model);
                }

                var token = _tokenService.GenerateToken(user);
                var refreshToken = await _refreshTokenService.GenerateAndSaveAsync(user.Id);

                Response.Cookies.Append("jwt", token, CreateCookieOptions(DateTime.UtcNow.AddMinutes(_jwtConfig.ExpiryMinutes)));

                Response.Cookies.Append("refreshToken", refreshToken, CreateCookieOptions(DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenExpiryDays)));

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refresh()
        {
            // Read the refresh token cookie
            if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            {
                return RedirectToAction(nameof(Login));
            }

            // Validate and Rotate
            var newToken = await _refreshTokenService.ValidateAndRotateAsync(refreshToken);

            // Failed Validation
            if (newToken == null)
            {
                Response.Cookies.Delete("jwt");
                Response.Cookies.Delete("refreshToken");

                return RedirectToAction(nameof(Login));
            }

            // Write new JWT Cookie
            Response.Cookies.Append("jwt", newToken.Value.AccessToken, CreateCookieOptions(DateTime.UtcNow.AddMinutes(_jwtConfig.ExpiryMinutes)));

            // Write new Refresh Token Cookie
            Response.Cookies.Append("refreshToken", newToken.Value.RefreshToken, CreateCookieOptions(DateTime.UtcNow.AddDays(_jwtConfig.RefreshTokenExpiryDays)));

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // 1. Read refresh token cookie
                if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
                {
                    // 2. Get token from database
                    var token = await _refreshTokenService.GetRefreshTokenAsync(refreshToken);

                    // 3. Revoke all user's refresh tokens
                    if (token != null)
                    {
                        await _refreshTokenService.RevokeAllUserTokensAsync(token.UserId);
                    }
                }
            }
            finally
            {
                // 4. Delete both cookies
                Response.Cookies.Delete("jwt");
                Response.Cookies.Delete("refreshToken");
            }

            // 5. Redirect to Login
            return RedirectToAction(nameof(Login));
        }
    }
}

