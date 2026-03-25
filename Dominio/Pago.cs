using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ObligatorioParte2P2.Models
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        public int ConsultaId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime FechaPago { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; }

        // Relación de navegación
        [ForeignKey("ConsultaId")]
        public virtual Consulta Consulta { get; set; }

        // Constructor sin parámetros requerido por EF
        public Pago()
        {
        }

        // Constructor con parámetros
        public Pago(int consultaId, DateTime fechaPago, decimal monto, string metodoPago)
        {
            ConsultaId = consultaId;
            FechaPago = fechaPago;
            Monto = monto;
            MetodoPago = metodoPago;
        }

        // Método para generar comprobante
        public string GenerarComprobante()
        {
            if (Consulta == null || Consulta.Paciente == null || Consulta.Medico == null)
            {
                return "Error: Faltan datos para generar el comprobante";
            }

            string comprobante = "\n";
            comprobante += "================================================\n";
            comprobante += "           CLINICA VIDA SANA\n";
            comprobante += "          COMPROBANTE DE PAGO\n";
            comprobante += "================================================\n";
            comprobante += "\n";
            comprobante += $"Nro. Comprobante: {IdPago}\n";
            comprobante += $"Fecha de Pago: {FechaPago:dd/MM/yyyy HH:mm}\n";
            comprobante += "\n";
            comprobante += "DATOS DEL PACIENTE:\n";
            comprobante += $"Nombre: {Consulta.Paciente.GetNombreCompleto()}\n";
            comprobante += $"DNI: {Consulta.Paciente.NumeroDocumento}\n";

            if (!string.IsNullOrEmpty(Consulta.Paciente.ObraSocial))
            {
                comprobante += $"Obra Social: {Consulta.Paciente.ObraSocial}\n";
            }

            comprobante += "\n";
            comprobante += "DATOS DE LA CONSULTA:\n";
            comprobante += $"Médico: Dr/a. {Consulta.Medico.GetNombreCompleto()}\n";
            comprobante += $"Especialidad: {Consulta.Medico.Especialidad}\n";
            comprobante += $"Fecha Consulta: {Consulta.FechaConsulta:dd/MM/yyyy}\n";
            comprobante += $"Hora: {Consulta.HoraConsulta}\n";
            comprobante += "\n";
            comprobante += "DATOS DEL PAGO:\n";
            comprobante += $"Método de Pago: {MetodoPago}\n";
            comprobante += $"Monto: ${Monto:0.00}\n";
            comprobante += "\n";
            comprobante += "================================================\n";
            comprobante += "        Gracias por su visita\n";
            comprobante += "================================================\n";

            return comprobante;
        }

        // Método para mostrar información
        public string MostrarInformacion()
        {
            return $"ID Pago: {IdPago} - Consulta: {ConsultaId} - Fecha: {FechaPago:dd/MM/yyyy} - Monto: ${Monto:0.00} - Método: {MetodoPago}";
        }
    }
}