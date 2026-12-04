namespace GMH_Creative.Models
{
    public class Proyectos
    {
        public int id_proyecto { get; set; }
        public string nombre_proyecto { get; set; }
        public string descripcion { get; set; }
        public string estado_proyecto { get; set; }
        public int id_usuario { get; set; }
        public DateTime? fecha_creacion { get; set; }
        public DateTime? fecha_finalizacion { get; set; }
    }
}