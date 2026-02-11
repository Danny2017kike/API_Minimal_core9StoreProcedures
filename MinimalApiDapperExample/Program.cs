using Microsoft.OpenApi.Models;
using MinimalApiDapperExample.Models;
using MinimalApiDapperExample.Repositories;

namespace MinimalApiDapperExample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);




            // Add services to the container.
            builder.Services.AddAuthorization();
            builder.Services.AddSingleton<IProductRepository, ProductRepository>();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MinimalApi Dapper Example",
                    Version = "v1",
                    Description = "CRUD de Products con Minimal APIs + Dapper"
                });
            });


            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/api/products", async (IProductRepository repo) =>
            {
                var products = await repo.GetAllAsync();
                return Results.Ok(products);
            });

            app.MapGet("/api/products/{id:int}", async (int id, IProductRepository repo) =>
            {
                var product = await repo.GetByIdAsync(id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            });

            app.MapPost("/api/products", async (ProductCreateDto dto, IProductRepository repo) =>
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    return Results.BadRequest("El nombre es requerido.");

                var newId = await repo.CreateAsync(dto);
                return Results.Created($"/api/products/{newId}", new { Id = newId });
            });

            app.MapPut("/api/products/{id:int}", async (int id, ProductUpdateDto dto, IProductRepository repo) =>
            {
                var existing = await repo.GetByIdAsync(id);
                if (existing is null)
                    return Results.NotFound(new { message = "Producto no encontrado" });
               // dto.CreatedAt = DateTime.UtcNow; // actualizar fec
                await repo.UpdateAsync(id, dto);
                //return Results.NoContent();
                return Results.Ok(new { message = "Producto actualizado correctamente" });
            });

            app.MapDelete("/api/products/{id:int}", async (int id, IProductRepository repo) =>
            {
                var existing = await repo.GetByIdAsync(id);
                if (existing is null)
                    return Results.NotFound();

                await repo.DeleteAsync(id);
                //return Results.NoContent();
                return Results.Ok(new { message = "Producto Eliminado correctamente" });
            });

            app.Run();

            
if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MinimalApi Dapper Example v1");
                    c.RoutePrefix = "swagger"; // UI en /swagger
                });
            }

        }
    }
}