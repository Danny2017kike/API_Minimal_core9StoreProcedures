using Dapper;
using Microsoft.Data.SqlClient;
using MinimalApiDapperExample.Entities;
using MinimalApiDapperExample.Models;

namespace MinimalApiDapperExample.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<int> CreateAsync(ProductCreateDto dto)
        {
            using var conn = CreateConnection();
            var newIdObj = await conn.QuerySingleAsync<dynamic>(
                "usp_Products_Insert",
                new { dto.Name, dto.Description, dto.Price,dto.CreatedAt },
                commandType: System.Data.CommandType.StoredProcedure);
            int newId = Convert.ToInt32(newIdObj.NewId);//Obtengo el ultimo numewro del ID
            return newId;
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
                "usp_Products_Delete",
                new { Id = id },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = CreateConnection();
            var result = await conn.QueryAsync<Product>(
                "usp_Products_GetAll",
                commandType: System.Data.CommandType.StoredProcedure);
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

        public async Task UpdateAsync(int id, ProductUpdateDto dto)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
                "usp_Products_Update",
                new { Id = id, dto.Name, dto.Description, dto.Price ,dto.CreatedAt},
                commandType: System.Data.CommandType.StoredProcedure);

        }
    }
}