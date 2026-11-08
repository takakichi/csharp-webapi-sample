using System.Data;
using System.Data.SqlClient;

namespace XmlWebServiceBatch
{
    public sealed class EmployeeRepository
    {
        private readonly string _connectionString;
        public EmployeeRepository(string connectionString) { _connectionString = connectionString; }

        public void Save(string id, string name)
        {
            const string sql = @"
UPDATE dbo.Employees SET Name = @Name WHERE Id = @Id;
IF @@ROWCOUNT = 0
    INSERT INTO dbo.Employees (Id, Name) VALUES (@Id, @Name);";
            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.VarChar, 20).Value = id;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
