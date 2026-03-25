using System;

namespace ClinicaVidaSana.Dominio
{
    // Clase base para personas del sistema
    public class Persona
    {
        // Atributos protegidos para encapsulamiento
        protected int id;
        protected string nombre;
        protected string apellido;
        protected string nombreUsuario;
        protected string contrasena;

        // Constructor
        public Persona(int id, string nombre, string apellido, string nombreUsuario, string contrasena)
        {
            this.id = id;
            this.nombre = nombre;
            this.apellido = apellido;
            this.nombreUsuario = nombreUsuario;
            this.contrasena = contrasena;
        }

        // Getters y Setters manuales
        public int GetId()
        {
            return id;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public void SetNombre(string valor)
        {
            nombre = valor;
        }

        public string GetApellido()
        {
            return apellido;
        }

        public void SetApellido(string valor)
        {
            apellido = valor;
        }

        public string GetNombreUsuario()
        {
            return nombreUsuario;
        }

        public void SetNombreUsuario(string valor)
        {
            nombreUsuario = valor;
        }

        public string GetContrasena()
        {
            return contrasena;
        }

        public void SetContrasena(string valor)
        {
            contrasena = valor;
        }

        // Método para obtener nombre completo
        public string GetNombreCompleto()
        {
            return nombre + " " + apellido;
        }

        // Método para validar login
        public bool ValidarCredenciales(string usuario, string clave)
        {
            return nombreUsuario == usuario && contrasena == clave;
        }
    }
}
