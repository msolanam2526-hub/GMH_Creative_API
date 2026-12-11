using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProyectoController : ControllerBase
    {
        // GET: api/ProyectoControllers
        [HttpGet]
        public ActionResult<List<Proyecto>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Proyecto>> result = null;
            SqlDataReader reader;
            List<Proyecto> proyectos = new List<Proyecto>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM PROYECTO", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Proyecto proyecto = new Proyecto();

                    proyecto.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    proyecto.nombre_proyecto = reader["nombre_proyecto"].ToString();
                    proyecto.descripcion = reader["descripcion"].ToString();
                    proyecto.estado_proyecto = reader["estado_proyecto"].ToString();
                    proyecto.id_usuario_creador = Convert.ToInt32(reader["id_usuario"]);
                    proyecto.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;
                    proyecto.fecha_finalizacion = reader["fecha_finalizacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_finalizacion"]) : null;

                    proyectos.Add(proyecto);
                }

                BD.Connexio.Close();

                result = Ok(proyectos);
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

        // GET api/ProyectoControllers/5
        [HttpGet("{id}")]
        public ActionResult<Proyecto> Get(int id)
        {
            string missatgeError = "";
            ActionResult<Proyecto> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM PROYECTO WHERE id_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Proyecto proyecto = new Proyecto();

                    proyecto.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    proyecto.nombre_proyecto = reader["nombre_proyecto"].ToString();
                    proyecto.descripcion = reader["descripcion"].ToString();
                    proyecto.estado_proyecto = reader["estado_proyecto"].ToString();
                    proyecto.id_usuario_creador = Convert.ToInt32(reader["id_usuario"]);
                    proyecto.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;
                    proyecto.fecha_finalizacion = reader["fecha_finalizacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_finalizacion"]) : null;

                    result = Ok(proyecto);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Projecte no trobat." });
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

        // POST api/ProyectoControllers
        [HttpPost]
        public ActionResult Post(Proyecto proyecto)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO PROYECTO (nombre_proyecto, descripcion, estado_proyecto, id_usuario) VALUES (@nombre_proyecto, @descripcion, @estado_proyecto, @id_usuario)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_proyecto", proyecto.nombre_proyecto);
            sqlCommand.Parameters.AddWithValue("@descripcion", proyecto.descripcion);
            sqlCommand.Parameters.AddWithValue("@estado_proyecto", proyecto.estado_proyecto);
            sqlCommand.Parameters.AddWithValue("@id_usuario", proyecto.id_usuario_creador);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Proyecto afegit correctament" });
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

        // PUT api/ProyectoControllers/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, Proyecto proyecto)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("UPDATE PROYECTO SET nombre_proyecto = @nombre_proyecto, descripcion = @descripcion, estado_proyecto = @estado_proyecto, id_usuario = @id_usuario, fecha_finalizacion = @fecha_finalizacion WHERE id_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_proyecto", proyecto.nombre_proyecto);
            sqlCommand.Parameters.AddWithValue("@descripcion", proyecto.descripcion);
            sqlCommand.Parameters.AddWithValue("@estado_proyecto", proyecto.estado_proyecto);
            sqlCommand.Parameters.AddWithValue("@id_usuario", proyecto.id_usuario_creador);
            sqlCommand.Parameters.AddWithValue("@fecha_finalizacion", (object?)proyecto.fecha_finalizacion ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Proyecto modificat correctament" });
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

        // DELETE api/ProyectoControllers/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM PROYECTO WHERE id_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Proyecto eliminat correctament" });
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