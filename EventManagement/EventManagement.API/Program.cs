
using EventManagement.Services.Concrete;
using EventMangement.Repository.Concrete;
using EventMangement.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.API
{
    public partial class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<EventDbContext>(option => option.UseSqlServer (builder.Configuration.GetConnectionString("DefualtConnection")));
            // Add services to the container using Scrutor.

            

            builder.Services.Scan(scan => scan
                .FromAssemblyOf<EventService>()
                .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Service")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );

            builder.Services.Scan(scan => scan
                .FromAssemblyOf<EventRepository>()
                .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Repository")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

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
    public partial  class Program{ }
}
