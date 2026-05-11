
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MediatR;
using TransactionApi.Data;
using TransactionApi.Business.Common.Behaviors;
using TransactionApi.Business.Common.Services;

namespace TransactionApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            builder.Services.AddScoped<ITransactionBusinessRules, TransactionBusinessRules>();
            builder.Services.AddSingleton<ITransactionReferenceGenerator, TransactionReferenceGenerator>();
            builder.Services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();
            builder.Services.AddSingleton<IDbConnectionFactory, PostgreSqlConnectionFactory>();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            DatabaseSeeder.SeedAsync(app.Services).GetAwaiter().GetResult();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
