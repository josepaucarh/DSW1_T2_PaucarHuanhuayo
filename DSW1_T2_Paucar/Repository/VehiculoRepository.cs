using System.Data;
using DSW1_T2_Paucar.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_Paucar.Repository;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public VehiculoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public IEnumerable<Vehiculo> ListarVehiculos()
    {
        var vehiculos = new List<Vehiculo>();
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_ListarVehiculos", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    vehiculos.Add(MapearVehiculo(reader));
            }
        }
        return vehiculos;
    }

    public Vehiculo? ObtenerPorId(int id)
    {
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_ObtenerVehiculo", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            using (SqlDataReader reader = command.ExecuteReader())
                return reader.Read() ? MapearVehiculo(reader) : null;
        }
    }

    public int RegistrarVehiculo(Vehiculo vehiculo)
    {
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_RegistrarVehiculo", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            AgregarDatos(command, vehiculo);
            var output = new SqlParameter("@IdGenerado", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(output);
            connection.Open();
            try
            {
                command.ExecuteNonQuery();
                return (int)output.Value;
            }
            catch (SqlException ex) when (ex.Number is 50001 or 50002 or 50003)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }
    }

    public bool ActualizarVehiculo(Vehiculo vehiculo)
    {
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_ActualizarVehiculo", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            AgregarDatos(command, vehiculo);
            connection.Open();
            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number is 50001 or 50002 or 50003)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }
    }

    public bool EliminarVehiculo(int id)
    {
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_EliminarVehiculo", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }

    public IEnumerable<Vehiculo> Buscar(string marca, string modelo)
    {
        var vehiculos = new List<Vehiculo>();
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_BuscarVehiculos", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca;
            command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo;
            connection.Open();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    vehiculos.Add(MapearVehiculo(reader));
            }
        }
        return vehiculos;
    }

    public bool CambiarEstado(int id, string estadoEsperado, string nuevoEstado)
    {
        using (SqlConnection connection = _connectionFactory.CreateConnection())
        using (SqlCommand command = new("usp_CambiarEstadoVehiculo", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@EstadoEsperado", SqlDbType.VarChar, 20).Value = estadoEsperado;
            command.Parameters.Add("@NuevoEstado", SqlDbType.VarChar, 20).Value = nuevoEstado;
            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }

    private static void AgregarDatos(SqlCommand command, Vehiculo vehiculo)
    {
        command.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa;
        command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca;
        command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo;
        command.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
        command.Parameters.Add("@Precio", SqlDbType.Decimal).Value = vehiculo.Precio;
        command.Parameters["@Precio"].Precision = 10;
        command.Parameters["@Precio"].Scale = 2;
        command.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;
    }

    private static Vehiculo MapearVehiculo(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Placa = reader.GetString(reader.GetOrdinal("Placa")),
        Marca = reader.GetString(reader.GetOrdinal("Marca")),
        Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
        Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
        Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
        Estado = reader.GetString(reader.GetOrdinal("Estado"))
    };
}
