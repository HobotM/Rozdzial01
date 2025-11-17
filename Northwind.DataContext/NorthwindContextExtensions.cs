using Microsoft.Data.SqlClient; //SqlConnectionStringBuilder
using Microsoft.EntityFrameworkCore;    //use sqlserver
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options; //IServiceCollections


namespace Northwind.EntityModels;

public static class NorthwindContextExtensions
{
    ///<summary>
    /// Dodaje NorthwindContext do kolekcji IServiceCollections
    /// Uzywa bazy danych SQL Server
    ///</summary>
    
    public static IServiceCollection AddNorthwindContext(this IServiceCollection services, string? connectionString = null)
    {
        if(connectionString == null)
        {
            SqlConnectionStringBuilder builder = new();
            builder.DataSource = ".";
            builder.InitialCatalog = "Northwind";
            builder.TrustServerCertificate = true;
            builder.MultipleActiveResultSets = true;
            builder.ConnectTimeout = 3;
            builder.IntegratedSecurity = true;

            connectionString = builder.ConnectionString;
        }

        services.AddDbContext<NorthwindContext>(options =>
        {
           options.UseSqlServer(connectionString);
        
        //protokolowanie wykonania polecen ef core w konsoli
            options.LogTo(Console.WriteLine, new[] {Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuting });


        },
        //Rejestrowanie z cyklem zycia Transient, aby unikac problemow ze wspolbieznoscia w projektach Blazor Server
        contextLifetime: ServiceLifetime.Transient,
        optionsLifetime: ServiceLifetime.Transient);

        return services;
    }

}