
using System.ComponentModel.DataAnnotations;

namespace ObligatorioParte2P2.Models
{
    public class Administrativo : Persona
    {
        [Required]
        [StringLength(20)]
        public string NumeroDocumento { get; set; }

        // Constructor sin parámetros requerido por EF
        public Administrativo() : base()
        {
        }

        // Constructor con parámetros
        public Administrativo(string nombre, string apellido, string numeroDocumento,
                            string email, string contrasena)
            : base(nombre, apellido, email, contrasena)
        {
            NumeroDocumento = numeroDocumento;
        }

        // Método para mostrar información
        public string MostrarInformacion()
        {
            return $"ID: {Id} - {GetNombreCompleto()} - DNI: {NumeroDocumento} - Usuario: {NombreUsuario}";
        }
    }
}