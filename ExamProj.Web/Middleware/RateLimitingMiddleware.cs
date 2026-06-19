using System.Collections.Concurrent;

namespace ExamProj.Web.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;

        private static readonly ConcurrentDictionary<string, Queue<DateTime>> _clients = new();

        private const int MaxRequests = 60;
        private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

        public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var now = DateTime.UtcNow;
            var windowStart = now - Window;

            var timestamps = _clients.GetOrAdd(ip, _ => new Queue<DateTime>());

            lock (timestamps)
            {
                while (timestamps.Count > 0 && timestamps.Peek() < windowStart)
                    timestamps.Dequeue();

                if (timestamps.Count >= MaxRequests)
                {
                    var retryAfter = (int)(timestamps.Peek() - windowStart).TotalSeconds + 1;
                    _logger.LogWarning("Rate limit exceeded for IP: {IP}", ip);
                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers["Retry-After"] = retryAfter.ToString();
                    context.Response.Redirect("/Home/TooManyRequests");
                    return;
                }

                timestamps.Enqueue(now);
            }

            await _next(context);
        }
    }
}
