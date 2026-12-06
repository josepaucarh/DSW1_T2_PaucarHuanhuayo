using Microsoft.Data.SqlClient;

namespace DSW1_T2_Paucar.Repository;

public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("VehiculosDb")
            ?? throw new InvalidOperationException("No se configuró la cadena VehiculosDb.");
    }

    public SqlConnection CreateConnection() => new(_connectionString);
}
