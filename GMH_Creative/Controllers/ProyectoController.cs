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

        // GET: api/Proyecto/con-usuarios
[HttpGet("con-usuarios")]
public ActionResult<List<Proyecto>> GetProyectosConUsers()
{
    string missatgeError = "";
    ActionResult<List<Proyecto>> result = null;
    SqlDataReader reader;
    Dictionary<int, Proyecto> proyectosDic = new Dictionary<int, Proyecto>();

    string query = @"
        SELECT 
            p.id_proyecto, p.nombre_proyecto, p.descripcion, p.estado_proyecto,
            p.id_usuario AS id_usuario_creador, p.fecha_creacion AS proyecto_fecha_creacion,
            p.fecha_finalizacion,
            u.id_usuario, u.nombre_usuario, u.email, u.idioma_preferido, u.id_rol,
            u.fecha_creacion AS usuario_fecha_creacion
        FROM PROYECTO p
        LEFT JOIN USUARIO_PROYECTO up ON p.id_proyecto = up.id_proyecto
        LEFT JOIN USUARIO u ON up.id_usuario = u.id_usuario";

    SqlCommand sqlCommand = new SqlCommand(query, BD.Connexio);

    try
    {
        BD.Connexio.Open();

        reader = sqlCommand.ExecuteReader();

        while (reader.Read())
        {
            int idProyecto = Convert.ToInt32(reader["id_proyecto"]);
          
            if (!proyectosDic.ContainsKey(idProyecto))
            {
                Proyecto proyecto = new Proyecto();
                proyecto.id_proyecto = idProyecto;
                proyecto.nombre_proyecto = reader["nombre_proyecto"].ToString();
                proyecto.descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString() : "";
                proyecto.estado_proyecto = reader["estado_proyecto"].ToString();
                proyecto.id_usuario_creador = Convert.ToInt32(reader["id_usuario_creador"]);
                proyecto.fecha_creacion = reader["proyecto_fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["proyecto_fecha_creacion"]) : null;
                proyecto.fecha_finalizacion = reader["fecha_finalizacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_finalizacion"]) : null;

                proyectosDic.Add(idProyecto, proyecto);
            }
          
            if (reader["id_usuario"] != DBNull.Value)
            {
                Usuario usuario = new Usuario();
                usuario.id_usuario = Convert.ToInt32(reader["id_usuario"]);
                usuario.nombre_usuario = reader["nombre_usuario"].ToString();
                usuario.email = reader["email"].ToString();
                usuario.contrasena = ""; 
                usuario.idioma_preferido = reader["idioma_preferido"].ToString();
                usuario.id_rol = Convert.ToInt32(reader["id_rol"]);
                usuario.fecha_creacion = reader["usuario_fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["usuario_fecha_creacion"]): null;

                proyectosDic[idProyecto].usuarios_asignados.Add(usuario);
            }
        }

        BD.Connexio.Close();

        result = Ok(proyectosDic.Values.ToList());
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