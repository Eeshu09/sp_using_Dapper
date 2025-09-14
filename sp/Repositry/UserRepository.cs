using Dapper;
using Microsoft.Data.SqlClient;
using sp.Model;
using System.Data;

namespace sp.Repositry
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        
        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Sp_dapper_crud");
        }

        private IDbConnection CreateConnection()
       => new SqlConnection(_connectionString);

        public async Task<int> Add(User user)
        {
            using var connection=CreateConnection();
            return await connection.ExecuteScalarAsync<int>("usp_AddUser", new {user.Name,user.Email,user.address,user.phoneNo,user.pincode},
                commandType:CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            using var connection = CreateConnection();
            var data= await connection.QueryAsync<User>("usp_GetUsers", commandType: CommandType.StoredProcedure);
            return data;
        }

        public async Task<bool> delete(Guid Id)
        {
            using var connection = CreateConnection();
            var rows= await connection.ExecuteAsync("usp_DeleteUser", new {Id=Id},commandType:CommandType.StoredProcedure);
            return rows > 0;
            }

        public async Task<bool> Update(User user)
        {
            using var connection = CreateConnection();
            var row= await connection.ExecuteAsync("usp_UpdateUser", new { user.Id, user.Name, user.Email, user.address, user.phoneNo, user.pincode }, commandType: CommandType.StoredProcedure);
            return row>0;
        }

        public  async Task<User> GetById(Guid Id)
        {
            using var connection = CreateConnection();
             var row=
                await connection.QueryFirstOrDefaultAsync<User>(
                "usp_GetUserById", new { Id = Id },
                commandType: CommandType.StoredProcedure);
            return row;
        }
    }
}
