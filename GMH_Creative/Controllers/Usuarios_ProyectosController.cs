using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Usuarios_ProyectosController : ControllerBase
    {
        // GET: api/Usuarios_Proyectos
        [HttpGet]
        public ActionResult<List<Usuarios_Proyectos>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Usuarios_Proyectos>> result = null;
            SqlDataReader reader;
            List<Usuarios_Proyectos> usuariosProyectos = new List<Usuarios_Proyectos>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM USUARIO_PROYECTO", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Usuarios_Proyectos usuarioProyecto = new Usuarios_Proyectos();

                    usuarioProyecto.id_usuario_proyecto = Convert.ToInt32(reader["id_usuario_proyecto"]);
                    usuarioProyecto.id_usuario = Convert.ToInt32(reader["id_usuario"]);
                    usuarioProyecto.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    usuarioProyecto.fecha_asignacion = reader["fecha_asignacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_asignacion"]) : null;

                    usuariosProyectos.Add(usuarioProyecto);
                }

                BD.Connexio.Close();

                result = Ok(usuariosProyectos);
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

        // GET api/Usuarios_Proyectos/5
        [HttpGet("{id}")]
        public ActionResult<Usuarios_Proyectos> Get(int id)
        {
            string missatgeError = "";
            ActionResult<Usuarios_Proyectos> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM USUARIO_PROYECTO WHERE id_usuario_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Usuarios_Proyectos usuarioProyecto = new Usuarios_Proyectos();

                    usuarioProyecto.id_usuario_proyecto = Convert.ToInt32(reader["id_usuario_proyecto"]);
                    usuarioProyecto.id_usuario = Convert.ToInt32(reader["id_usuario"]);
                    usuarioProyecto.id_proyecto = Convert.ToInt32(reader["id_proyecto"]);
                    usuarioProyecto.fecha_asignacion = reader["fecha_asignacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_asignacion"]) : null;

                    result = Ok(usuarioProyecto);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Assignació de projecte no trobada." });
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

        // POST api/Usuarios_Proyectos
        [HttpPost]
        public ActionResult Post(Usuarios_Proyectos usuarioProyecto)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO USUARIO_PROYECTO (id_usuario, id_proyecto) VALUES (@id_usuario, @id_proyecto)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_usuario", usuarioProyecto.id_usuario);
            sqlCommand.Parameters.AddWithValue("@id_proyecto", usuarioProyecto.id_proyecto);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario proyecto afegit correctament" });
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

        // PUT api/Usuarios_Proyectos/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, Usuarios_Proyectos usuarioProyecto)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("UPDATE USUARIO_PROYECTO SET id_usuario = @id_usuario, id_proyecto = @id_proyecto WHERE id_usuario_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@id_usuario", usuarioProyecto.id_usuario);
            sqlCommand.Parameters.AddWithValue("@id_proyecto", usuarioProyecto.id_proyecto);
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario proyecto modificat correctament" });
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

        // DELETE api/Usuarios_Proyectos/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM USUARIO_PROYECTO WHERE id_usuario_proyecto = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario proyecto eliminat correctament" });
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