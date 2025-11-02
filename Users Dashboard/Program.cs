
using Microsoft.EntityFrameworkCore;
using Users_Dashboard.Context;
using Users_Dashboard.Interfaces;
using Users_Dashboard.Services;

namespace Users_Dashboard
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Con"));
            });

            builder.Services.AddScoped<IUser, UserRepository>();


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("my", policy => {
                    policy.AllowAnyOrigin()         // ==> (3)
                    .AllowAnyMethod()
                    .AllowAnyHeader();

                });
            });


            var app = builder.Build();

            
            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
                app.UseSwagger();
                app.UseSwaggerUI();
            //}

            app.UseCors("my");

            app.UseAuthorization();

           
            app.MapControllers();

            app.Run();
        }
    }
}
