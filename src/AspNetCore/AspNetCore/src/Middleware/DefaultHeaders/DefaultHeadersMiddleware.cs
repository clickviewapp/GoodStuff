namespace ClickView.GoodStuff.AspNetCore.Middleware.DefaultHeaders
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;

    /// <summary>
    /// Middleware to add a set of default headers specified in <see cref="DefaultHeadersMiddlewareOptions"/> to every response
    /// </summary>
    /// <param name="next"></param>
    /// <param name="options"></param>
    public class DefaultHeadersMiddleware(RequestDelegate next, IOptions<DefaultHeadersMiddlewareOptions> options)
    {
        private readonly RequestDelegate _next = next;
        private readonly DefaultHeadersMiddlewareOptions _options = options.Value;

        /// <summary>
        /// Invokes the logic of the middleware
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public Task Invoke(HttpContext context)
        {
            if (_options.DefaultHeaders.Count == 0)
                return _next(context);

            context.Response.OnStarting((ctx) =>
            {
                var httpContext = (HttpContext) ctx;

                foreach (var (key, value) in _options.DefaultHeaders)
                {
                    httpContext.Response.Headers.TryAdd(key, value);
                }

                return Task.CompletedTask;
            }, context);

            return _next(context);
        }
    }
}
