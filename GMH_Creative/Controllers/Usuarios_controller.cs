using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Usuarios_controller : ControllerBase
    {
        // GET: api/Usuarios_controller
        [HttpGet]
        public ActionResult<List<Usuarios>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Usuarios>> result = null;
            SqlDataReader reader;
            List<Usuarios> usuarios = new List<Usuarios>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM USUARIO", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Usuarios usuario = new Usuarios();

                    usuario.id_usuario = Convert.ToInt32(reader["id_usuario"]);
                    usuario.nombre_usuario = reader["nombre_usuario"].ToString();
                    usuario.email = reader["email"].ToString();
                    usuario.contrasenya = reader["contrasenya"].ToString();
                    usuario.idioma_preferido = reader["idioma_preferido"].ToString();
                    usuario.id_rol = Convert.ToInt32(reader["id_rol"]);
                    usuario.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;

                    usuarios.Add(usuario);
                }

                BD.Connexio.Close();

                result = Ok(usuarios);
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

        // GET api/Usuarios_controller/5
        [HttpGet("{id}")]
        public ActionResult<Usuarios> Get(int id)
        {
            string missatgeError = "";
            ActionResult<Usuarios> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM USUARIO WHERE id_usuario = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Usuarios usuario = new Usuarios();

                    usuario.id_usuario = Convert.ToInt32(reader["id_usuario"]);
                    usuario.nombre_usuario = reader["nombre_usuario"].ToString();
                    usuario.email = reader["email"].ToString();
                    usuario.contrasenya = reader["contrasenya"].ToString();
                    usuario.idioma_preferido = reader["idioma_preferido"].ToString();
                    usuario.id_rol = Convert.ToInt32(reader["id_rol"]);
                    usuario.fecha_creacion = reader["fecha_creacion"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_creacion"]) : null;

                    result = Ok(usuario);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Usuari no trobat." });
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

        // POST api/Usuarios_controller
        [HttpPost]
        public ActionResult Post(Usuarios usuario)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO USUARIO (nombre_usuario, email, contrasenya, idioma_preferido, id_rol) VALUES (@nombre_usuario, @email, @contrasenya, @idioma_preferido, @id_rol)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_usuario", usuario.nombre_usuario);
            sqlCommand.Parameters.AddWithValue("@email", usuario.email);
            sqlCommand.Parameters.AddWithValue("@contrasenya", usuario.contrasenya);
            sqlCommand.Parameters.AddWithValue("@idioma_preferido", string.IsNullOrEmpty(usuario.idioma_preferido) ? "ES" : usuario.idioma_preferido);
            sqlCommand.Parameters.AddWithValue("@id_rol", usuario.id_rol);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario afegit correctament" });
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

        // PUT api/Usuarios_controller/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, Usuarios usuario)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("UPDATE USUARIO SET nombre_usuario = @nombre_usuario, email = @email, contrasenya = @contrasenya, idioma_preferido = @idioma_preferido, id_rol = @id_rol WHERE id_usuario = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_usuario", usuario.nombre_usuario);
            sqlCommand.Parameters.AddWithValue("@email", usuario.email);
            sqlCommand.Parameters.AddWithValue("@contrasenya", usuario.contrasenya);
            sqlCommand.Parameters.AddWithValue("@idioma_preferido", usuario.idioma_preferido);
            sqlCommand.Parameters.AddWithValue("@id_rol", usuario.id_rol);
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario modificat correctament" });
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

        // DELETE api/Usuarios_controller/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM USUARIO WHERE id_usuario = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Usuario eliminat correctament" });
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