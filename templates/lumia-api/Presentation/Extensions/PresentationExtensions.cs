using LumiaFoundation.AspNetCore.Web.ClientAuthentication;
using LumiaFoundation.Core.TimeService;
using LumiaFoundation.Http.Client.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Presentation.Corretoras;

namespace Presentation.Extensions;

public static class PresentationExtensions
{
    public static void AddRazorPagesService(this IServiceCollection services)
    {
        services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizeFolder("/");
            options.Conventions.AllowAnonymousToPage("/Login");
            options.Conventions.AllowAnonymousToPage("/Register");
            options.Conventions.AllowAnonymousToPage("/Error");
        });
    }

    public static void AddSessionTokenStore(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddDistributedMemoryCache();
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromHours(8);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });
        services.Configure<SessionTokenStoreOptions>(options => options.SessionKey = "Esqueleto.ApiToken");
    }

    public static void AddApiSessionCookie(this IServiceCollection services)
    {
        services.AddScoped<ApiSessionCookieEvents>();
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Login";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = false;
                options.EventsType = typeof(ApiSessionCookieEvents);
                options.Cookie.Name = "Esqueleto.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
        services.AddAuthorization();
    }

    public static void AddApiResourceClientService(this IServiceCollection services)
    {
        services.AddApiResourceClient<ICorretoraApi, CorretoraApi>();
    }

    public static void AddDataProviders(this IServiceCollection services)
    {
        services.AddScoped<IDateTimeProvider, UtcDateTimeProvider>();
    }
}
