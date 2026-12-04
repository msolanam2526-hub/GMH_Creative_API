using Microsoft.Data.SqlClient;

namespace GMH_Creative.Models
{
    public class BD 
    {
        //public static SqlConnection Connexio { get; set; } = new SqlConnection(
            //"Server=localhost;Database=gespro_dam04;User Id=sa;Password=politecnics;TrustServerCertificate=True;");

        public static SqlConnection Connexio { get; set; } = new SqlConnection(
            "Server=vps-5d4cfa08.vps.ovh.net;Database=gespro_dam04;User Id=gespro_dam04;Password=Gespro_dam04;TrustServerCertificate=True;");
}
}