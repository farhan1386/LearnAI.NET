using LearnAI.Web.Models;
using LearnAI.WebClients;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace LearnAI.Web.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly DynamicClient _dynamicClient;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AccountController(DynamicClient dynamicClient)
        {
            _dynamicClient = dynamicClient;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null, CancellationToken cancellationToken = default)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("auth/login", new
                {
                    email = model.Email,
                    password = model.Password
                }, cancellationToken);

                var user = JsonSerializer.Deserialize<UserSessionDto>(rawJson, _jsonOptions);
                if (user == null || user.Uid == Guid.Empty)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login response.");
                    return View(model);
                }

                await SignInUserAsync(user);

                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ExtractApiError(ex, "Invalid email or password."));
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                string rawJson = await _dynamicClient.SendPostReturnStringAsync("auth/register", new
                {
                    firstName = model.FirstName,
                    lastName = model.LastName,
                    email = model.Email,
                    phone = model.Phone,
                    password = model.Password
                }, cancellationToken);

                var user = JsonSerializer.Deserialize<UserSessionDto>(rawJson, _jsonOptions);
                if (user != null && user.Uid != Guid.Empty)
                {
                    await SignInUserAsync(user);
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ExtractApiError(ex, "Registration failed."));
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        private async Task SignInUserAsync(UserSessionDto user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Uid.ToString()),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        private static string ExtractApiError(Exception ex, string fallback)
        {
            try
            {
                int jsonStart = ex.Message.IndexOf('{');
                if (jsonStart >= 0)
                {
                    using var doc = JsonDocument.Parse(ex.Message[jsonStart..]);
                    if (doc.RootElement.TryGetProperty("error", out var errProp) ||
                        doc.RootElement.TryGetProperty("Error", out errProp))
                    {
                        return errProp.GetString() ?? fallback;
                    }
                }
            }
            catch
            {
            }

            return fallback;
        }
    }
}