using GMH_Creative.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        // GET: api/Roles
        [HttpGet]
        public ActionResult<List<Rol>> Get()
        {
            string missatgeError = "";
            ActionResult<List<Rol>> result = null;
            SqlDataReader reader;
            List<Rol> roles = new List<Rol>();

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM ROL", BD.Connexio);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    Rol rol = new Rol();

                    rol.id_rol = Convert.ToInt32(reader["id_rol"]);
                    rol.nombre_rol = reader["nombre_rol"].ToString();

                    roles.Add(rol);
                }

                BD.Connexio.Close();

                result = Ok(roles);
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

        // GET api/Roles/5
        [HttpGet("{id}")]
        public ActionResult<Rol> Get(int id)
        {
            string missatgeError = "";
            ActionResult<Rol> result = null;
            SqlDataReader reader;

            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM ROL WHERE id_rol = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    Rol rol = new Rol();

                    rol.id_rol = Convert.ToInt32(reader["id_rol"]);
                    rol.nombre_rol = reader["nombre_rol"].ToString();

                    result = Ok(rol);
                }
                else
                {
                    result = NotFound(new { missatgeError = "Rol no trobat." });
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

        // POST api/Roles
        [HttpPost]
        public ActionResult Post(Rol rol)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("INSERT INTO ROL (nombre_rol) VALUES (@nombre_rol)", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_rol", rol.nombre_rol);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Rol afegit correctament" });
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

        // PUT api/Roles/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, Rol rol)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("UPDATE ROL SET nombre_rol = @nombre_rol WHERE id_rol = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@nombre_rol", rol.nombre_rol);
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Rol modificat correctament" });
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

        // DELETE api/Roles/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            string missatgeError = "";
            ActionResult result = null;

            SqlCommand sqlCommand = new SqlCommand("DELETE FROM ROL WHERE id_rol = @Id", BD.Connexio);
            sqlCommand.Parameters.Clear();
            sqlCommand.Parameters.AddWithValue("@Id", id);

            try
            {
                BD.Connexio.Open();

                sqlCommand.ExecuteNonQuery();

                BD.Connexio.Close();

                result = Ok(new { missatge = "Rol eliminat correctament" });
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