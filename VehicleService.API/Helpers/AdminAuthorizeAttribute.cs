using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace VehicleService.API.Helpers;

public class AdminAuthorizeAttribute
    : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(
        AuthorizationFilterContext context)
    {
        var role =
            context.HttpContext.User.Claims
                .FirstOrDefault(x =>
                    x.Type.Contains("role"))
                ?.Value;

        if (role != "Admin")
        {
            context.Result =
                new UnauthorizedResult();
        }
    }
}