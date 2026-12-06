using Microsoft.Data.SqlClient;

namespace DSW1_T2_Paucar.Repository;

public interface IDbConnectionFactory
{
    SqlConnection CreateConnection();
}
