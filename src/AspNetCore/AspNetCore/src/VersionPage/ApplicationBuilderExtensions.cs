namespace ClickView.GoodStuff.AspNetCore.VersionPage;

using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

public static class ApplicationBuilderExtensions
{
    extension(IApplicationBuilder app)
    {
        public IApplicationBuilder UseVersionPage(PathString path, ApplicationInformation information)
        {
            ArgumentNullException.ThrowIfNull(app);
            ArgumentNullException.ThrowIfNull(information);

            app.UseVersionPageCore(path, [information]);

            return app;
        }

        public IApplicationBuilder UseVersionPage(PathString path, ApplicationInformation information,
            VersionPageOptions options)
        {
            ArgumentNullException.ThrowIfNull(app);
            ArgumentNullException.ThrowIfNull(information);
            ArgumentNullException.ThrowIfNull(options);

            app.UseVersionPageCore(path, [information, Options.Create(options)]);

            return app;
        }

        private void UseVersionPageCore(PathString path, object[] args)
        {
            app.MapWhen(Predicate, b => b.UseMiddleware<VersionPageMiddleware>(args));

            return;

            bool Predicate(HttpContext c) => c.Request.Path.StartsWithSegments(path, out var remaining) &&
                                             string.IsNullOrEmpty(remaining);
        }
    }
}
