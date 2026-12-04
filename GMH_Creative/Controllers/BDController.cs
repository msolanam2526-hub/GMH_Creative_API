using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GMH_Creative.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BdController : ControllerBase
    {
        public static String MissatgeError(SqlException sqlException)
        {
            String missatgeError = "";

            switch (sqlException.Number)
            {
                case 2:
                    missatgeError = "No es pot connectar amb el servidor de base de dades.";
                    break;
                case 547:
                    missatgeError = "El registre té dades relacionades.";
                    break;
                case 2601:
                    missatgeError = "Registre duplicat.";
                    break;
                case 2627:
                    missatgeError = "Registre duplicat.";
                    break;
                case 18456:
                    missatgeError = "Error a l'iniciar la sessió.";
                    break;
                default:
                    missatgeError = sqlException.Number + " - " + sqlException.Message;
                    break;
            }

            return missatgeError;
        }
    }
}
