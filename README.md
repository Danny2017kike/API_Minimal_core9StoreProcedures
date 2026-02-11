Video # 110 Crear Crud Minimal API con Dapper

1. Crear base de datos en SQL SERVER

```python
CREATE TABLE MinimalApiDapperDb
USE MinimalApiDapperDb

```
2. Crear Tabla Products

```python
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(18,2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
```

3. Crear procedimientos almacenados

```python
-- Obtener todos
CREATE PROCEDURE usp_Products_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Description, Price, CreatedAt FROM Products ORDER BY Id;
END
GO

-- Obtener por id
CREATE PROCEDURE usp_Products_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Description, Price, CreatedAt FROM Products WHERE Id = @Id;
END
GO

-- Insertar
CREATE PROCEDURE usp_Products_Insert
    @Name NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @Price DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Products (Name, Description, Price)
    VALUES (@Name, @Description, @Price);

    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

-- Actualizar
CREATE PROCEDURE usp_Products_Update
    @Id INT,
    @Name NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @Price DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Products
    SET Name = @Name,
        Description = @Description,
        Price = @Price
    WHERE Id = @Id;
END
GO

-- Eliminar
CREATE PROCEDURE usp_Products_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Products WHERE Id = @Id;
END
GO
```

4. Crear proyecto en Visual Studio (WEB API REST, Deshabilitar el uso de Controllers)

5. Instalar Paquetes 

```python
-Install-Package Dapper
-Install-Package Microsoft.Data.SqlClient
```

6. Agregar cadena de conexion en appsettings.json

```json
 "ConnectionStrings": {
   "DefaultConnection": "Server=DESKTOP-K1BPDQU\\SQLEXPRESS;Database=MinimalApiDapperDb;Integrated Security=True;TrustServerCertificate=True;Encrypt=false"
 }
```

7. Crear carpeta Entities y agregar la entidad Product

```c#
public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
```
8. Crear carpeta Models y agregar Dtos

```c#
    public class ProductCreateDto
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }

    public class ProductUpdateDto
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }
```
9.Crear carpeta Repositories y agregar IProductRepository
```c#
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<int> CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(int id, ProductUpdateDto dto);
        Task DeleteAsync(int id);
    }
```
10. Dentro de la carpeta Repositories agregar la clase ProductRepository

```c#
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;
        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = CreateConnection();
            var result = await conn.QueryAsync<Product>("usp_Products_GetAll", commandType: System.Data.CommandType.StoredProcedure);
            return result;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Product>(
                "usp_Products_GetById",
                new { Id = id },
                commandType: System.Data.CommandType.StoredProcedure);
            return result;
        }

        public async Task<int> CreateAsync(ProductCreateDto dto)
        {
            using var conn = CreateConnection();
            // devuelve el id insertado
            var newIdObj = await conn.QuerySingleAsync<dynamic>(
                "usp_Products_Insert",
                new { Name = dto.Name, Description = dto.Description, Price = dto.Price },
                commandType: System.Data.CommandType.StoredProcedure);
            // QuerySingleAsync devuelve un objeto dinámico con NewId
            int newId = Convert.ToInt32(newIdObj.NewId);
            return newId;
        }

        public async Task UpdateAsync(int id, ProductUpdateDto dto)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
                "usp_Products_Update",
                new { Id = id, Name = dto.Name, Description = dto.Description, Price = dto.Price },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
                "usp_Products_Delete",
                new { Id = id },
                commandType: System.Data.CommandType.StoredProcedure);
        }
    }
```

11. Instalar Paquete para la UI de Swagger

```python
Install-Package Swashbuckle.AspNetCore
```

12. En la clase Program.cs

```c#
builder.Services.AddSingleton<IProductRepository, ProductRepository>();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

13. Agregar los EndPoints siempre en el Program.cs


--endpoints--
```c#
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
        return Results.BadRequest("Name is required.");

    var newId = await repo.CreateAsync(dto);
    return Results.Created($"/api/products/{newId}", new { Id = newId });
});

app.MapPut("/api/products/{id:int}", async (int id, ProductUpdateDto dto, IProductRepository repo) =>
{
    var existing = await repo.GetByIdAsync(id);
    if (existing is null) return Results.NotFound();

    await repo.UpdateAsync(id, dto);
    return Results.NoContent();
});

app.MapDelete("/api/products/{id:int}", async (int id, IProductRepository repo) =>
{
    var existing = await repo.GetByIdAsync(id);
    if (existing is null) return Results.NotFound();

    await repo.DeleteAsync(id);
    return Results.NoContent();
});
```
