
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

namespace Octo.ProgramDesigner
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()

            //===============================================================
              .AddJsonOptions(options =>
              {
                  options.JsonSerializerOptions.Converters.Add(
                      new JsonStringEnumConverter()
                  );            
                  
               });
            //===============================================================

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //===============================================================
            builder.Services.AddSingleton<IProgramRepository, InMemoryProgramRepository>();
            //===============================================================

            builder.Services.AddScoped<
                IProgramValidationService,
                ProgramValidationService>();

            //===============================================================

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins("http://127.0.0.1:5500",
                                     "http://localhost:5500")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            //===============================================================


            var app = builder.Build();
            app.UseCors("AllowFrontend");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
