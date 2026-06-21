using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrbitNet.Web.Security;

public class BasicAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private const string Usuario = "orbitnet_admin";
    private const string Contrasena = "USAC_ECYS_2026";

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string? authorization = context.HttpContext.Request.Headers["Authorization"];

        if (string.IsNullOrWhiteSpace(authorization))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!authorization.StartsWith("Basic "))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        string base64 = authorization.Substring("Basic ".Length);

        string credenciales;

        try
        {
            byte[] bytes = Convert.FromBase64String(base64);
            credenciales = Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        string credencialesCorrectas = Usuario + ":" + Contrasena;

        if (credenciales != credencialesCorrectas)
        {
            context.Result = new UnauthorizedResult();
            return;
        }
    }
}