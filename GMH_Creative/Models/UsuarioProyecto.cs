namespace GMH_Creative.Models
{
    public class UsuarioProyecto
    {
        public int id_usuario_proyecto { get; set; }
        public int id_usuario { get; set; }
        public int id_proyecto { get; set; }
        public DateTime? fecha_asignacion { get; set; }
    }
}