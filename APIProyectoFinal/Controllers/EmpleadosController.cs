using APIProyectoFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APIProyectoFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EmpleadosController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString => _configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/Empleados
        [HttpGet]
        public IActionResult GetEmpleados()
        {
            List<Empleado> empleados = new List<Empleado>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerEmpleados", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    empleados.Add(new Empleado
                    {
                        ID_Empleado = Convert.ToInt32(reader["ID_Empleado"]),
                        Nombre = reader["Nombre"].ToString()!,
                        Apellido = reader["Apellido"].ToString()!,
                        Direccion = reader["Direccion"].ToString()!,
                        Telefono = reader["Telefono"].ToString()!,
                        Email = reader["Email"].ToString()!,
                        Cargo = reader["Cargo"].ToString()!,
                        Departamento = reader["Departamento"].ToString()!,
                        Salario = Convert.ToDecimal(reader["Salario"]),
                        Estado = reader["Estado"].ToString()!,
                        FechaNacimiento = reader["Fecha_Nacimiento"] as DateTime?,
                        FechaIngreso = reader["Fecha_Ingreso"] as DateTime?
                    });
                }
            }

            return Ok(empleados);
        }

        // GET: api/Empleados/5
        [HttpGet("{id}")]
        public IActionResult GetEmpleado(int id)
        {
            Empleado? empleado = null;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerEmpleadoPorId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Empleado", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    empleado = new Empleado
                    {
                        ID_Empleado = Convert.ToInt32(reader["ID_Empleado"]),
                        Nombre = reader["Nombre"].ToString()!,
                        Apellido = reader["Apellido"].ToString()!,
                        Direccion = reader["Direccion"].ToString()!,
                        Telefono = reader["Telefono"].ToString()!,
                        Email = reader["Email"].ToString()!,
                        Cargo = reader["Cargo"].ToString()!,
                        Departamento = reader["Departamento"].ToString()!,
                        Salario = Convert.ToDecimal(reader["Salario"]),
                        Estado = reader["Estado"].ToString()!,
                        FechaNacimiento = reader["Fecha_Nacimiento"] as DateTime?,
                        FechaIngreso = reader["Fecha_Ingreso"] as DateTime?
                    };
                }
            }

            if (empleado == null)
                return NotFound("Empleado no encontrado.");

            return Ok(empleado);
        }

        // POST: api/Empleados
        [HttpPost]
        public IActionResult AddEmpleado([FromBody] Empleado empleado)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spAgregarEmpleado", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);
                cmd.Parameters.AddWithValue("@Direccion", empleado.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono);
                cmd.Parameters.AddWithValue("@Email", empleado.Email);
                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);
                cmd.Parameters.AddWithValue("@Departamento", empleado.Departamento);
                cmd.Parameters.AddWithValue("@Salario", empleado.Salario);
                cmd.Parameters.AddWithValue("@Estado", empleado.Estado);
                cmd.Parameters.AddWithValue("@Fecha_Nacimiento", (object?)empleado.FechaNacimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Fecha_Ingreso", (object?)empleado.FechaIngreso ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Empleado agregado exitosamente.");
        }

        // PUT: api/Empleados/5
        [HttpPut("{id}")]
        public IActionResult UpdateEmpleado(int id, [FromBody] Empleado empleado)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spActualizarEmpleado", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Empleado", id);
                cmd.Parameters.AddWithValue("@Nombre", empleado.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", empleado.Apellido);
                cmd.Parameters.AddWithValue("@Direccion", empleado.Direccion);
                cmd.Parameters.AddWithValue("@Telefono", empleado.Telefono);
                cmd.Parameters.AddWithValue("@Email", empleado.Email);
                cmd.Parameters.AddWithValue("@Cargo", empleado.Cargo);
                cmd.Parameters.AddWithValue("@Departamento", empleado.Departamento);
                cmd.Parameters.AddWithValue("@Salario", empleado.Salario);
                cmd.Parameters.AddWithValue("@Estado", empleado.Estado);
                cmd.Parameters.AddWithValue("@Fecha_Nacimiento", (object?)empleado.FechaNacimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Fecha_Ingreso", (object?)empleado.FechaIngreso ?? DBNull.Value);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Empleado no encontrado.");
            }
            return Ok("Empleado actualizado exitosamente.");
        }

        // DELETE: api/Empleados/5
        [HttpDelete("{id}")]
        public IActionResult DeleteEmpleado(int id)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spEliminarEmpleado", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Empleado", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Empleado no encontrado.");
            }
            return Ok("Empleado eliminado exitosamente.");
        }
    }
}
