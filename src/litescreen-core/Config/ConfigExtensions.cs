using Microsoft.Extensions.DependencyInjection;
using System;

namespace LitescreenCore.Config
{
    public static class ConfigExtensions
    {
        /// <summary>
        /// Registers the Litescreen API config section from the active profile as a singleton in the DI container.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static IServiceCollection AddLitescreenApiConfig(this IServiceCollection services)
        {
            var activeProfileConfig = ConfigService.GetActiveProfileConfig();
            var apiConfig = ConfigService.ValidateApiConfig(activeProfileConfig);
            services.AddSingleton(apiConfig);
            return services;
        }

        /// <summary>
        /// Registers the Litescreen Console config section from the active profile as a singleton in the DI container.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddLitescreenConsoleConfig(this IServiceCollection services)
        {
            var activeProfileConfig = ConfigService.GetActiveProfileConfig();
            var consoleConfig = ConfigService.ValidateConsoleConfig(activeProfileConfig);
            services.AddSingleton(consoleConfig);
            return services;
        }
    }
}
