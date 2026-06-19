using Microsoft.Data.SqlClient;

namespace ExamProj.Web.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error occurred.");
                context.Response.Redirect("/Home/Error?message=Verilənlər bazasında xəta baş verdi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");
                context.Response.Redirect("/Home/Error?message=Gözlənilməz xəta baş verdi.");
            }
        }
    }
}
