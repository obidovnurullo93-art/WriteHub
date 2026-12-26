using Domain.DbModel;
using Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data
{
    public static class DbSeeder
    {
        private static readonly string[] RolesToSeed =
        {
            RoleNames.Administrator,
            RoleNames.Moderator,
            RoleNames.User
        };

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbSeeder));

            await SeedRolesAsync(roleManager, logger);

            await SeedUserAsync(userManager, configuration, logger, "Administrator", RoleNames.Administrator);
            await SeedUserAsync(userManager, configuration, logger, "Moderator", RoleNames.Moderator);
            await SeedUserAsync(userManager, configuration, logger, "User", RoleNames.User);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager, ILogger logger)
        {
            foreach (var roleName in RolesToSeed)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                    continue;

                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                if (!result.Succeeded)
                {
                    logger.LogError(
                        "Не удалось создать роль {RoleName}: {Errors}",
                        roleName,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        private static async Task SeedUserAsync(
            UserManager<User> userManager,
            IConfiguration configuration,
            ILogger logger,
            string configKey,
            string roleName)
        {
            var email = configuration[$"SeedUsers:{configKey}:Email"];
            var password = configuration[$"SeedUsers:{configKey}:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Пропущена инициализация тестового пользователя '{ConfigKey}': не задана конфигурация SeedUsers:{ConfigKey}:Email / SeedUsers:{ConfigKey}:Password.",
                    configKey, configKey, configKey);
                return;
            }

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return;

            var user = new User
            {
                UserName = email,
                Email = email,
                FirstName = configKey,
                LastName = "Seed",
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                logger.LogError(
                    "Не удалось создать тестового пользователя {Email}: {Errors}",
                    email,
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            var roleResult = await userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
            {
                logger.LogError(
                    "Не удалось назначить роль {RoleName} пользователю {Email}: {Errors}",
                    roleName,
                    email,
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
