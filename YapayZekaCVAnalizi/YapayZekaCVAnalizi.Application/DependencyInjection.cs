using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using YapayZekaCVAnalizi.Application.Behaviors;
using YapayZekaCVAnalizi.Application.Services;

namespace YapayZekaCVAnalizi.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection).Assembly);

            services.AddMediatR(conf =>
            {
                conf.RegisterServicesFromAssemblies(typeof(DependencyInjection).Assembly);
                conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddHttpClient<ICvAnalysisService, CvAnalysisService>();
            services.AddHttpClient<OllamaInitializationService>();

            return services;
        }
    }
}
