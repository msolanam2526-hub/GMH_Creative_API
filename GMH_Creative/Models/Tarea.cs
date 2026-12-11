namespace GMH_Creative.Models
{
    public class Tarea
    {
        public int id_tarea { get; set; }
        public int id_proyecto { get; set; }
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public string nivel_urgencia { get; set; }
        public string estado { get; set; }
        public double horas_estimadas { get; set; }
        public double horas_invertidas { get; set; }
        public string? apuntes { get; set; }
        public DateTime? fecha_creacion { get; set; }
        public DateTime? fecha_limite { get; set; }
        public DateTime? fecha_finalizacion { get; set; }
    }
}