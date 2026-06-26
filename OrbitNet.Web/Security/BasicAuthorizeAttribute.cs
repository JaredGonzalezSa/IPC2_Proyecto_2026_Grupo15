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
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "No se proporcionó el header Authorization."
            })
            { StatusCode = 401 };
            return;
        }

        if (!authorization.StartsWith("Basic "))
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "El esquema de autenticación debe ser 'Basic'."
            })
            { StatusCode = 401 };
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
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "El valor Base64 del header Authorization es inválido."
            })
            { StatusCode = 401 };
            return;
        }

        string credencialesCorrectas = Usuario + ":" + Contrasena;

        if (credenciales != credencialesCorrectas)
        {
            context.Result = new JsonResult(new
            {
                status = "Unauthorized",
                details = "Las credenciales proporcionadas son incorrectas."
            })
            { StatusCode = 401 };
            return;
        }
    }
}