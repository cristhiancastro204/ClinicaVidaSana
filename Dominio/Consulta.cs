using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ObligatorioParte2P2.Models
{
    public class Consulta
    {
        [Key]
        public int IdConsulta { get; set; }

        [Required]
        public int PacienteId { get; set; }

        [Required]
        public int MedicoId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaConsulta { get; set; }

        [Required]
        [StringLength(10)]
        public string HoraConsulta { get; set; }

        [Required]
        [StringLength(20)]
        public string EstadoConsulta { get; set; }

        // Relaciones de navegación
        [ForeignKey("PacienteId")]
        public virtual Paciente Paciente { get; set; }

        [ForeignKey("MedicoId")]
        public virtual Medico Medico { get; set; }

        // Relación con Pago
        public virtual Pago? Pago { get; set; }

        // Constructor sin parámetros requerido por EF
        public Consulta()
        {
        }

        // Constructor con parámetros
        public Consulta(int pacienteId, int medicoId, DateTime fechaConsulta,
                       string horaConsulta, string estadoConsulta)
        {
            PacienteId = pacienteId;
            MedicoId = medicoId;
            FechaConsulta = fechaConsulta;
            HoraConsulta = horaConsulta;
            EstadoConsulta = estadoConsulta;
        }

        // Método para verificar si está agendada
        public bool EstaAgendada()
        {
            return EstadoConsulta == "Agendada";
        }

        // Método para verificar si fue realizada
        public bool FueRealizada()
        {
            return EstadoConsulta == "Realizada";
        }

        // Método para verificar si fue cancelada
        public bool FueCancelada()
        {
            return EstadoConsulta == "Cancelada";
        }

        // Método para cancelar consulta
        public bool Cancelar()
        {
            if (EstaAgendada())
            {
                EstadoConsulta = "Cancelada";
                return true;
            }
            return false;
        }

        // Método para marcar como realizada
        public bool MarcarComoRealizada()
        {
            if (EstaAgendada())
            {
                EstadoConsulta = "Realizada";
                return true;
            }
            return false;
        }

        // Método para mostrar información
        public string MostrarInformacion()
        {
            return $"ID: {IdConsulta} - Paciente ID: {PacienteId} - Médico ID: {MedicoId} - Fecha: {FechaConsulta:dd/MM/yyyy} - Hora: {HoraConsulta} - Estado: {EstadoConsulta}";
        }
    }
}