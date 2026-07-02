//cuando el usuario elige un idioma, guarda la preferencia en una cookie que dura 1 año y lo regresa a la misma página donde estaba.
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace OrbitNet_NetCore.Controllers;

public class LanguageController : Controller
{
    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            }
        );

        return LocalRedirect(returnUrl ?? "/");
    }
}
