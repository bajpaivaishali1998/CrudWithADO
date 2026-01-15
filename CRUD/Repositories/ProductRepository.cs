using CRUD.Models;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;


namespace CRUD.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _cs;

        public ProductRepository(IConfiguration config)
        {
            _cs = config.GetConnectionString("DefaultConnection");
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var list = new List<Product>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetAllProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;

            await con.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Product
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Price = (decimal)reader["Price"],
                    Quantity = (int)reader["Quantity"]
                });
            }
            return list;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_GetProductById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();
            var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            return new Product
            {
                Id = (int)reader["Id"],
                Name = reader["Name"].ToString(),
                Price = (decimal)reader["Price"],
                Quantity = (int)reader["Quantity"]
            };
        }
        public async Task<int> AddAsync(Product p)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_InsertProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", p.Name);
            cmd.Parameters.AddWithValue("@Price", p.Price);
            cmd.Parameters.AddWithValue("@Quantity", p.Quantity);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> UpdateAsync(Product p)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_UpdateProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", p.Id);
            cmd.Parameters.AddWithValue("@Name", p.Name);
            cmd.Parameters.AddWithValue("@Price", p.Price);
            cmd.Parameters.AddWithValue("@Quantity", p.Quantity);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("sp_DeleteProduct", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }
    }
}
