using IceCreamShop.Application.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IceCreamShop.Api.Security;

/// <summary>
/// Restringe la accion al rol Manager. El cajero cobra, pero no administra el catalogo.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ManagerOnlyAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Items["Session"] as SessionInfo;

        if (session is null || !string.Equals(session.Role, "Manager", StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ObjectResult(new { error = "Solo un administrador puede cambiar el catalogo." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
