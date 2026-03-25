
using System.ComponentModel.DataAnnotations;


namespace ObligatorioParte2P2.Models
{
    public class Paciente : Persona
    {
        [Required]
        [StringLength(20)]
        public string NumeroDocumento { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [Phone]
        [StringLength(15)]
        public string Telefono { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string? ObraSocial { get; set; }

        // Relación con Consultas
        public virtual ICollection<Consulta> Consultas { get; set; }

        // Constructor sin parámetros requerido por EF
        public Paciente() : base()
        {
            Consultas = new HashSet<Consulta>();
        }

        // Constructor con parámetros
        public Paciente(string nombre, string apellido, string numeroDocumento,
                       DateTime fechaNacimiento, string telefono, string email,
                       string obraSocial, string contrasena)
            : base(nombre, apellido, email, contrasena)
        {
            NumeroDocumento = numeroDocumento;
            FechaNacimiento = fechaNacimiento;
            Telefono = telefono;
            Email = email;
            ObraSocial = obraSocial;
            Consultas = new HashSet<Consulta>();
        }

        // Método para calcular edad
        public int CalcularEdad()
        {
            DateTime hoy = DateTime.Now;
            int edad = hoy.Year - FechaNacimiento.Year;

            if (hoy.Month < FechaNacimiento.Month ||
                (hoy.Month == FechaNacimiento.Month && hoy.Day < FechaNacimiento.Day))
            {
                edad--;
            }

            return edad;
        }

        // Método para mostrar información
        public string MostrarInformacion()
        {
            string info = $"ID: {Id} - {GetNombreCompleto()} - DNI: {NumeroDocumento} - Edad: {CalcularEdad()} - Tel: {Telefono} - Email: {Email}";

            if (!string.IsNullOrEmpty(ObraSocial))
            {
                info += $" - OS: {ObraSocial}";
            }

            return info;
        }
    }
}