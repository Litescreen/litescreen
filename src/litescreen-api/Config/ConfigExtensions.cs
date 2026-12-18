namespace LitescreenApi.Config
{
    public static class ConfigExtensions
    {
        /// <summary>
        /// Registers the pre-selected Litescreen config active profile as a singleton in the DI container.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static IServiceCollection AddLitescreenConfigActiveProfile(this IServiceCollection services)
        {
            var activeProfileConfig = LitescreenCore.Config.ConfigService.GetActiveProfileConfig()
                ?? throw new InvalidOperationException("Could not find active profile in config file.");
            services.AddSingleton(activeProfileConfig);
            return services;
        }
    }
}
