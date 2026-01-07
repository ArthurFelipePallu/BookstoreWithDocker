using Bookstore.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
namespace Bookstore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BookStoreConnection");
        services.AddDbContext<BookStoreDbContext>(options => 
                                                options.UseNpgsql(connectionString,
                                                    b => b.MigrationsAssembly(typeof(BookStoreDbContext).Assembly.FullName)));

        // services.AddHttpClient<IQuoteServicePort, QuoteServiceHttpAdapter>(client =>
        // {
        //     client.BaseAddress = new Uri(configuration.GetSection("QuoteService:BaseUrl").Value);
        // }) ;
        services.AddScoped<IBookRepository, BookRepository>();
        return services;
    }
}