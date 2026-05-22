using APIProyectoFinal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APIProyectoFinal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EvaluacionesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EvaluacionesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string ConnectionString => _configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/Evaluaciones
        [HttpGet]
        public IActionResult GetEvaluaciones()
        {
            List<Evaluacion> evaluaciones = new List<Evaluacion>();

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerEvaluaciones", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    evaluaciones.Add(new Evaluacion
                    {
                        ID_Evaluacion = Convert.ToInt32(reader["ID_Evaluacion"]),
                        ID_Empleado = Convert.ToInt32(reader["ID_Empleado"]),
                        FechaEvaluacion = Convert.ToDateTime(reader["Fecha_Evaluacion"]),
                        Comentarios = reader["Comentarios"].ToString()!,
                        Puntuacion = Convert.ToInt32(reader["Puntuacion"])
                    });
                }
            }

            return Ok(evaluaciones);
        }

        // GET: api/Evaluaciones/5
        [HttpGet("{id}")]
        public IActionResult GetEvaluacion(int id)
        {
            Evaluacion? evaluacion = null;

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spObtenerEvaluacionPorId", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Evaluacion", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    evaluacion = new Evaluacion
                    {
                        ID_Evaluacion = Convert.ToInt32(reader["ID_Evaluacion"]),
                        ID_Empleado = Convert.ToInt32(reader["ID_Empleado"]),
                        FechaEvaluacion = Convert.ToDateTime(reader["Fecha_Evaluacion"]),
                        Comentarios = reader["Comentarios"].ToString()!,
                        Puntuacion = Convert.ToInt32(reader["Puntuacion"])
                    };
                }
            }

            if (evaluacion == null)
                return NotFound("Evaluación no encontrada.");

            return Ok(evaluacion);
        }

        // POST: api/Evaluaciones
        [HttpPost]
        public IActionResult AddEvaluacion([FromBody] Evaluacion evaluacion)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spAgregarEvaluacion", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Empleado", evaluacion.ID_Empleado);
                cmd.Parameters.AddWithValue("@Fecha_Evaluacion", (object?)evaluacion.FechaEvaluacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Comentarios", evaluacion.Comentarios);
                cmd.Parameters.AddWithValue("@Puntuacion", evaluacion.Puntuacion);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Evaluación agregada exitosamente.");
        }

        // PUT: api/Evaluaciones/5
        [HttpPut("{id}")]
        public IActionResult UpdateEvaluacion(int id, [FromBody] Evaluacion evaluacion)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spActualizarEvaluacion", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Evaluacion", id);
                cmd.Parameters.AddWithValue("@Comentarios", evaluacion.Comentarios);
                cmd.Parameters.AddWithValue("@Puntuacion", evaluacion.Puntuacion);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Evaluación no encontrada.");
            }
            return Ok("Evaluación actualizada exitosamente.");
        }

        // DELETE: api/Evaluaciones/5
        [HttpDelete("{id}")]
        public IActionResult DeleteEvaluacion(int id)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("spEliminarEvaluacion", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@ID_Evaluacion", id);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound("Evaluación no encontrada.");
            }
            return Ok("Evaluación eliminada exitosamente.");
        }
    }
}
