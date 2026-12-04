using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Asignacion_TareasController : ControllerBase
    {
        // GET: api/Asignacion_Tareas
        [HttpGet]
        public ActionResult<List<Asignaciones_Tareas>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Asignaciones_Tareas>> result = null;
            SqlDataReader reader;
            List<Asignaciones_Tareas> asignaciones = new List<Asignaciones_Tareas>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM ASIGNACION_TAREA", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Asignaciones_Tareas asignacion = new Asignaciones_Tareas();

                    asignacion.id_tarea = Convert.ToInt32(reader["id_tarea"]);
                    asignacion.id_usuario_proyecto = Convert.ToInt32(reader["id_usuario_proyecto"]);
                    asignacion.fecha_asignacion = reader["fecha_asignacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_asignacion"]) : null;

                    asignaciones.Add(asignacion);
                }

                BD.Connexio.Close();

                result = Ok(asignaciones);
            }
            catch (SqlException sqlException)
            {
                missatgeError = BdController.MissatgeError(sqlException);
                result = BadRequest(new { missatgeError = missatgeError });
            }
            finally
            {
                if (BD.Connexio.State == System.Data.ConnectionState.Open)
                {
                    BD.Connexio.Close();
                }
            }

            return result;
        }

        // GET api/Asignacion_Tareas/1/2
        [HttpGet("{id_tarea}/{id_usuario_proyecto}")]
        public ActionResult<Asignaciones_Tareas> Get(int id_tarea, int id_usuario_proyecto)
        {
            string missatgeError = "";
            ActionResult<Asignaciones_Tareas> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM ASIGNACION_TAREA WHERE id_tarea = @id_tarea AND id_usuario_proyecto = @id_usuario_proyecto", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_tarea", id_tarea);
            sqlCommand.Parameters.AddWithValue("@id_usuario_proyecto", id_usuario_proyecto);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Asignaciones_Tareas asignacion = new Asignaciones_Tareas();

                    asignacion.id_tarea = Convert.ToInt32(reader["id_tarea"]);
                    asignacion.id_usuario_proyecto = Convert.ToInt32(reader["id_usuario_proyecto"]);
                    asignacion.fecha_asignacion = reader["fecha_asignacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_asignacion"]) : null;

                    result = Ok(asignacion);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Assignació de tasca no trobada." });
                }

                BD.Connexio.Close();
            }
            catch (SqlException sqlException)
            {
                missatgeError = BdController.MissatgeError(sqlException);
                result = BadRequest(new { missatgeError = missatgeError });
            }
            finally
            {
                if (BD.Connexio.State == System.Data.ConnectionState.Open)
                {
                    BD.Connexio.Close();
                }
            }

            return result;
        }

        // POST api/Asignacion_Tareas
        [HttpPost]
        public ActionResult Post(Asignaciones_Tareas asignacion)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO ASIGNACION_TAREA (id_tarea, id_usuario_proyecto) VALUES (@id_tarea, @id_usuario_proyecto)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_tarea", asignacion.id_tarea);
            sqlCommand.Parameters.AddWithValue("@id_usuario_proyecto", asignacion.id_usuario_proyecto);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Asignacion de tarea afegida correctament" });
            }
            catch (SqlException sqlException)
            {
                missatgeError = BdController.MissatgeError(sqlException);
                result = BadRequest(new { missatgeError = missatgeError });
            }
            finally
            {
                if (BD.Connexio.State == System.Data.ConnectionState.Open)
                {
                    BD.Connexio.Close();
                }
            }

            return result;
        }

        // PUT api/Asignacion_Tareas/1/2
        [HttpPut("{id_tarea}/{id_usuario_proyecto}")]
        public ActionResult Put(int id_tarea, int id_usuario_proyecto, Asignaciones_Tareas asignacion)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("UPDATE ASIGNACION_TAREA SET id_tarea = @id_tarea_nueva, id_usuario_proyecto = @id_usuario_proyecto_nuevo WHERE id_tarea = @id_tarea AND id_usuario_proyecto = @id_usuario_proyecto", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_tarea_nueva", asignacion.id_tarea);
            sqlCommand.Parameters.AddWithValue("@id_usuario_proyecto_nuevo", asignacion.id_usuario_proyecto);
            sqlCommand.Parameters.AddWithValue("@id_tarea", id_tarea);
            sqlCommand.Parameters.AddWithValue("@id_usuario_proyecto", id_usuario_proyecto);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Asignacion de tarea modificat correctament" });
            }
            catch (SqlException sqlException)
            {
                missatgeError = BdController.MissatgeError(sqlException);
                result = BadRequest(new { missatgeError = missatgeError });
            }
            finally
            {
                if (BD.Connexio.State == System.Data.ConnectionState.Open)
                {
                    BD.Connexio.Close();
                }
            }

            return result;
        }

        // DELETE api/Asignacion_Tareas/1/2
        [HttpDelete("{id_tarea}/{id_usuario_proyecto}")]
        public ActionResult Delete(int id_tarea, int id_usuario_proyecto)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM ASIGNACION_TAREA WHERE id_tarea = @id_tarea AND id_usuario_proyecto = @id_usuario_proyecto", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_tarea", id_tarea);
            sqlCommand.Parameters.AddWithValue("@id_usuario_proyecto", id_usuario_proyecto);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Asignacion de tarea eliminat correctament" });
            }
            catch (SqlException sqlException)
            {
                missatgeError = BdController.MissatgeError(sqlException);
                result = BadRequest(new { missatgeError = missatgeError });
            }
            finally
            {
                if (BD.Connexio.State == System.Data.ConnectionState.Open)
                {
                    BD.Connexio.Close();
                }
            }

            return result;
        }
    }
}