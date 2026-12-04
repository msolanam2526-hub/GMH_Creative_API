using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        // GET: api/Tareas
        [HttpGet]
        public ActionResult<List<Tareas>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Tareas>> result = null;
            SqlDataReader reader;
            List<Tareas> tareas = new List<Tareas>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TAREA", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Tareas tarea = new Tareas();

                    tarea.id_tarea = Convert.ToInt32(reader["id_tarea"]);
                    tarea.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    tarea.titulo = reader["titulo"].ToString();
                    tarea.descripcion = reader["descripcion"].ToString();
                    tarea.nivel_urgencia = reader["nivel_urgencia"].ToString();
                    tarea.estado = reader["estado"].ToString();
                    tarea.horas_estimadas = Convert.ToDouble(reader["horas_estimadas"]);
                    tarea.horas_invertidas = reader["horas_invertidas"] != DBNull.Value ? Convert.ToDouble(reader["horas_invertidas"]) : 0;
                    tarea.apuntes = reader["apuntes"] != DBNull.Value ? reader["apuntes"].ToString() : null;
                    tarea.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;
                    tarea.fecha_limite = Convert.ToDateTime(reader["fecha_limite"]);
                    tarea.fecha_finalizacion = reader["fecha_finalizacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_finalizacion"]) : null;

                    tareas.Add(tarea);
                }

                BD.Connexio.Close();

                result = Ok(tareas);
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

        // GET api/Tareas/5
        [HttpGet("{id}")]
        public ActionResult<Tareas> Get(int id)
        {
            string missatgeError = "";
            ActionResult<Tareas> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TAREA WHERE id_tarea = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Tareas tarea = new Tareas();

                    tarea.id_tarea = Convert.ToInt32(reader["id_tarea"]);
                    tarea.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    tarea.titulo = reader["titulo"].ToString();
                    tarea.descripcion = reader["descripcion"].ToString();
                    tarea.nivel_urgencia = reader["nivel_urgencia"].ToString();
                    tarea.estado = reader["estado"].ToString();
                    tarea.horas_estimadas = Convert.ToDouble(reader["horas_estimadas"]);
                    tarea.horas_invertidas = reader["horas_invertidas"] != DBNull.Value ? Convert.ToDouble(reader["horas_invertidas"]) : 0;
                    tarea.apuntes = reader["apuntes"] != DBNull.Value ? reader["apuntes"].ToString() : null;
                    tarea.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;
                    tarea.fecha_limite = Convert.ToDateTime(reader["fecha_limite"]);
                    tarea.fecha_finalizacion = reader["fecha_finalizacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_finalizacion"]) : null;

                    result = Ok(tarea);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Tasca no trobada." });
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

        // POST api/Tareas
        [HttpPost]
        public ActionResult Post(Tareas tarea)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO TAREA (id_proyecto, titulo, descripcion, nivel_urgencia, estado, horas_estimadas, horas_invertidas, apuntes, fecha_limite) VALUES (@id_proyecto, @titulo, @descripcion, @nivel_urgencia, @estado, @horas_estimadas, @horas_invertidas, @apuntes, @fecha_limite)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_proyecto", tarea.id_proyecto);
            sqlCommand.Parameters.AddWithValue("@titulo", tarea.titulo);
            sqlCommand.Parameters.AddWithValue("@descripcion", tarea.descripcion);
            sqlCommand.Parameters.AddWithValue("@nivel_urgencia", tarea.nivel_urgencia);
            sqlCommand.Parameters.AddWithValue("@estado", string.IsNullOrEmpty(tarea.estado) ? "No empezada" : tarea.estado);
            sqlCommand.Parameters.AddWithValue("@horas_estimadas", tarea.horas_estimadas);
            sqlCommand.Parameters.AddWithValue("@horas_invertidas", tarea.horas_invertidas);
            sqlCommand.Parameters.AddWithValue("@apuntes", (object?)tarea.apuntes ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@fecha_limite", tarea.fecha_limite);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Tarea afegida correctament" });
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

        // PUT api/Tareas/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, Tareas tarea)
        {
            string missatgeError = "";
            ActionResult result = null;

            // Si el empleado marca la tarea como Finalizada y no se envió fecha, se guarda la fecha actual automáticamente
            DateTime? fechaFin = tarea.fecha_finalizacion;
            if (tarea.estado == "Finalizada" && fechaFin == null)
            {
                fechaFin = DateTime.Now;
            }

            SqlCommand sqlCommand = new SqlCommand("UPDATE TAREA SET id_proyecto = @id_proyecto, titulo = @titulo, descripcion = @descripcion, nivel_urgencia = @nivel_urgencia, estado = @estado, horas_estimadas = @horas_estimadas, horas_invertidas = @horas_invertidas, apuntes = @apuntes, fecha_limite = @fecha_limite, fecha_finalizacion = @fecha_finalizacion WHERE id_tarea = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_proyecto", tarea.id_proyecto);
            sqlCommand.Parameters.AddWithValue("@titulo", tarea.titulo);
            sqlCommand.Parameters.AddWithValue("@descripcion", tarea.descripcion);
            sqlCommand.Parameters.AddWithValue("@nivel_urgencia", tarea.nivel_urgencia);
            sqlCommand.Parameters.AddWithValue("@estado", tarea.estado);
            sqlCommand.Parameters.AddWithValue("@horas_estimadas", tarea.horas_estimadas);
            sqlCommand.Parameters.AddWithValue("@horas_invertidas", tarea.horas_invertidas);
            sqlCommand.Parameters.AddWithValue("@apuntes", (object?)tarea.apuntes ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@fecha_limite", tarea.fecha_limite);
            sqlCommand.Parameters.AddWithValue("@fecha_finalizacion", (object?)fechaFin ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Tarea modificat correctament" });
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

        // DELETE api/Tareas/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM TAREA WHERE id_tarea = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Tarea eliminat correctament" });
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