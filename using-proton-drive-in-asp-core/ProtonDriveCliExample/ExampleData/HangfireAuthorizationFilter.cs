using Hangfire.Dashboard;
using System.Diagnostics.CodeAnalysis;

namespace ProtonDriveCliExample.ExampleData
{
    public sealed class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // Allow all authenticated users to see the Dashboard.
            return httpContext.User.Identity?.IsAuthenticated ?? false;
        }
    }
}
