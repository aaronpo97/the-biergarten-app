using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Api.Features.Users.Services;
using Biergarten.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Features.Users.DependencyInjection;

/// <summary>Adds Users feature services to the dependency-injection container.</summary>
public static class FeaturesUsersServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the token services, the repositories and ASP.NET Core Identity as scoped
    ///     services.
    /// </summary>
    /// <remarks>
    ///     <see cref="UserManager{TUser}" /> uses <see cref="DapperUserStore" /> and
    ///     <see cref="Argon2PasswordHasher" />.
    /// </remarks>
    public static IServiceCollection AddFeaturesUsers(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ITokenInfrastructure, JwtInfrastructure>();
        services.AddScoped<IPasswordInfrastructure, Argon2Infrastructure>();
        services.AddScoped<IUserListRepository, UserListRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserFollowRepository, UserFollowRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRefreshTokenHasher, RefreshTokenHasher>();

        // Do not call AddDefaultTokenProviders(). It registers DataProtectorTokenProvider<TUser>,
        // which requires IDataProtectionProvider. A console application does not register that
        // service, and the constructor of UserManager fails without it. ITokenService supplies the
        // tokens for account confirmation.
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = true;

            // RegisterUserValidator enforces the rules for passwords and usernames. The checks of
            // Identity are off, so that the rules are in only one place.
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 1;
        });

        services.AddScoped<DapperUserStore>();
        services.AddScoped<IUserStore<ApplicationUser>>(sp =>
            sp.GetRequiredService<DapperUserStore>()
        );
        services.AddScoped<IUserEmailStore<ApplicationUser>>(sp =>
            sp.GetRequiredService<DapperUserStore>()
        );
        services.AddScoped<IUserPasswordStore<ApplicationUser>>(sp =>
            sp.GetRequiredService<DapperUserStore>()
        );
        services.AddScoped<IPasswordHasher<ApplicationUser>, Argon2PasswordHasher>();

        return services;
    }
}
