using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RockPaperScissors.Application.Interfaces;
using RockPaperScissors.Application.Services;
using RockPaperScissors.Infrastructure.Persistence;

namespace RockPaperScissors.Infrastructure
{

    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IGameRepository, GameRepository>();
            services.AddScoped<GameService>();

            return services;
        }
    }


}
