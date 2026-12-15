using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.HttpLogging;

namespace Fresca.Web
{
    // Kubernetes liveness/readiness probes send "User-Agent: kube-probe/<major>.<minor>".
    internal sealed class SkipProbesInterceptor : IHttpLoggingInterceptor
    {
        public ValueTask OnRequestAsync(HttpLoggingInterceptorContext logContext)
        {
            if (logContext.HttpContext.Request.Headers.UserAgent.ToString().StartsWith("kube-probe/", StringComparison.Ordinal))
            {
                logContext.LoggingFields = HttpLoggingFields.None;
            }
            return ValueTask.CompletedTask;
        }

        public ValueTask OnResponseAsync(HttpLoggingInterceptorContext logContext) => ValueTask.CompletedTask;
    }
}
