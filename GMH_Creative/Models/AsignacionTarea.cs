namespace GMH_Creative.Models
{
    public class AsignacionTarea
    {
        public int id_tarea { get; set; }
        public int id_usuario_proyecto { get; set; }
        public DateTime? fecha_asignacion { get; set; }
    }
}