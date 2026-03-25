using ObligatorioParte2P2.Data;
using System.ComponentModel.DataAnnotations;


namespace ObligatorioParte2P2.Models
{
    public class Medico : Persona
    {
        [Required]
        [StringLength(100)]
        public string Especialidad { get; set; }

        [Required]
        [StringLength(20)]
        public string Matricula { get; set; }

        [Required]
        [StringLength(200)]
        public string DiasAtencion { get; set; }

        [Required]
        [StringLength(200)]
        public string HorariosDisponibles { get; set; }

        // Relación con Consultas
        public virtual ICollection<Consulta> Consultas { get; set; }

        // Constructor sin parámetros requerido por EF
        public Medico() : base()
        {
            Consultas = new HashSet<Consulta>();
        }

        // Constructor con parámetros
        public Medico(string nombre, string apellido, string especialidad,
                     string matricula, string email, string contrasena,
                     string diasAtencion, string horariosDisponibles)
            : base(nombre, apellido, email, contrasena)
        {
            Especialidad = especialidad;
            Matricula = matricula;
            DiasAtencion = diasAtencion;
            HorariosDisponibles = horariosDisponibles;
            Consultas = new HashSet<Consulta>();
        }

        // Método para verificar si puede atender más pacientes en un día
        public bool PuedeAtenderMas(DateTime fecha, ApplicationDbContext context)
        {
            int consultasDelDia = context.Consultas
                .Count(c => c.MedicoId == Id &&
                           c.FechaConsulta.Date == fecha.Date &&
                           c.EstadoConsulta == "Agendada");

            return consultasDelDia < 6;
        }

        // Método para verificar si atiende en un día específico
        public bool AtiendeEnDia(string dia)
        {
            return DiasAtencion.ToLower().Contains(dia.ToLower());
        }

        // Método para mostrar información
        public string MostrarInformacion()
        {
            return $"ID: {Id} - Dr/a. {GetNombreCompleto()} - Especialidad: {Especialidad} - Matrícula: {Matricula} - Días: {DiasAtencion} - Horarios: {HorariosDisponibles}";
        }
    }
}