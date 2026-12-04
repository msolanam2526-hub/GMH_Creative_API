namespace GMH_Creative.Models
{
    public class Usuarios
    {
        public int id_usuario { get; set; }
        public string nombre_usuario { get; set; }
        public string email { get; set; }
        public string contrasenya { get; set; }
        public string idioma_preferido { get; set; }
        public int id_rol { get; set; }
        public DateTime? fecha_creacion { get; set; }
    }
}