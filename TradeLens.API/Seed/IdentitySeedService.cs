using Microsoft.AspNetCore.Identity;
using TradeLens.Domain;

namespace TradeLens.API
{
    public class IdentitySeedService : IHostedService
    {
        private static readonly string[] Roles = { "Admin", "User" };

        private readonly IServiceProvider _services;
        private readonly IConfiguration _config;
        private readonly ILogger<IdentitySeedService> _log;

        public IdentitySeedService(IServiceProvider services, IConfiguration config,
                                   ILogger<IdentitySeedService> log)
        {
            _services = services;
            _config = config;
            _log = log;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _services.CreateScope();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                foreach (var role in Roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }

                var email = _config["Seed:AdminEmail"];
                var password = _config["Seed:AdminPassword"];
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    _log.LogInformation("No admin seed settings found, skipping admin creation.");
                    return;
                }

                email = email.Trim().ToLowerInvariant();
                if (await users.FindByEmailAsync(email) is not null) return;

                var admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = _config["Seed:AdminName"] ?? "Administrator"
                };

                var result = await users.CreateAsync(admin, password);
                if (result.Succeeded)
                {
                    await users.AddToRolesAsync(admin, Roles);
                    _log.LogInformation("Admin account {Email} created.", email);
                }
                else
                {
                    _log.LogWarning("Could not create the admin account: {Errors}",
                        string.Join(" ", result.Errors.Select(e => e.Description)));
                }
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Identity seeding failed. Have the database migrations been applied?");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}