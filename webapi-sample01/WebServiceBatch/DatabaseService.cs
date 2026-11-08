using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Save(List<ItemData> items)
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            conn.Open();
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    const string sql = @"
UPDATE Items WITH (UPDLOCK, SERIALIZABLE)
SET Name = @Name, Price = @Price
WHERE Id = @Id;
IF @@ROWCOUNT = 0
BEGIN
    INSERT INTO Items (Id, Name, Price)
    VALUES (@Id, @Name, @Price);
END";
                    using (var cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int);
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100);
                        var price = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
                        price.Precision = 18;
                        price.Scale = 2;

                        foreach (var item in items)
                        {
                            cmd.Parameters["@Id"].Value = item.Id;
                            cmd.Parameters["@Name"].Value = (object)item.Name ?? DBNull.Value;
                            cmd.Parameters["@Price"].Value = item.Price;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
