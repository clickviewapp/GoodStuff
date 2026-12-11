namespace ClickView.GoodStuff.AspNetCore.Middleware.DefaultHeaders
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// Options for <see cref="DefaultHeadersMiddleware"/>
    /// </summary>
    public class DefaultHeadersMiddlewareOptions
    {
        /// <summary>
        /// The collection of default headers
        /// </summary>
        public IDictionary<string, StringValues> DefaultHeaders
        {
            get;
            set => field = value ?? throw new ArgumentNullException(nameof(value));
        } = new Dictionary<string, StringValues>();
    }
}
