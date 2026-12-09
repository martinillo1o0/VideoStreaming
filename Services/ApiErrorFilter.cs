using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Backend.Services;

public class ApiErrorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ArgumentException argument)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = argument.Message });
        }
        else if (context.Exception is DbUpdateException { InnerException: SqlException sql } && sql.Number is 547 or 2601 or 2627)
        {
            context.Result = new BadRequestObjectResult(new { mensaje = "No se pudo guardar o eliminar: existe una relación o un valor duplicado." });
        }
        else return;
        context.ExceptionHandled = true;
    }
}
