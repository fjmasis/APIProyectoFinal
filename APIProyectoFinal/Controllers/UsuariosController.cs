using APIProyectoFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APIProyectoFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public UsuariosController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString => _configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/Usuarios
        [HttpGet]
        public IActionResult GetUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerUsuarios", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    usuarios.Add(new Usuario
                    {
                        ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]),
                        Username = reader["Usuario"].ToString()!,
                        Password = reader["Contraseña"].ToString()!,
                        Rol = reader["Rol"].ToString()!
                    });
                }
            }

            return Ok(usuarios);
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public IActionResult GetUsuario(int id)
        {
            Usuario? usuario = null;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerUsuarioPorId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Usuario", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]),
                        Username = reader["Usuario"].ToString()!,
                        Password = reader["Contraseña"].ToString()!,
                        Rol = reader["Rol"].ToString()!
                    };
                }
            }

            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            return Ok(usuario);
        }

        // POST: api/Usuarios/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            Usuario? usuario = null;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spLoginUsuario", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Usuario", request.Username);
                cmd.Parameters.AddWithValue("@Contraseña", request.Password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    usuario = new Usuario
                    {
                        ID_Usuario = Convert.ToInt32(reader["ID_Usuario"]),
                        Username = reader["Usuario"].ToString()!,
                        Password = reader["Contraseña"].ToString()!,
                        Rol = reader["Rol"].ToString()!
                    };
                }
            }

            if (usuario == null)
                return Unauthorized("Credenciales incorrectas.");

            return Ok(new
            {
                mensaje = "Login exitoso.",
                usuario.ID_Usuario,
                usuario.Username,
                usuario.Rol
            });
        }

        // POST: api/Usuarios
        [HttpPost]
        public IActionResult AddUsuario([FromBody] Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spAgregarUsuario", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Usuario", usuario.Username);
                cmd.Parameters.AddWithValue("@Contraseña", usuario.Password);
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Usuario agregado exitosamente.");
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public IActionResult UpdateUsuario(int id, [FromBody] Usuario usuario)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spActualizarUsuario", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Usuario", id);
                cmd.Parameters.AddWithValue("@Usuario", usuario.Username);
                cmd.Parameters.AddWithValue("@Contraseña", usuario.Password);
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Usuario no encontrado.");
            }
            return Ok("Usuario actualizado exitosamente.");
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public IActionResult DeleteUsuario(int id)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spEliminarUsuario", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Usuario", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Usuario no encontrado.");
            }
            return Ok("Usuario eliminado exitosamente.");
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
