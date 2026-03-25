using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class GestorAdministrativos
    {
        private Administrativo[] administrativos;
        private int cantidadAdministrativos;
        private int capacidadMaxima;

        // Constructor
        public GestorAdministrativos(int capacidad)
        {
            capacidadMaxima = capacidad;
            administrativos = new Administrativo[capacidadMaxima];
            cantidadAdministrativos = 0;
        }

        // Método para agregar administrativo
        public bool AgregarAdministrativo(Administrativo administrativo)
        {
            if (cantidadAdministrativos < capacidadMaxima)
            {
                administrativos[cantidadAdministrativos] = administrativo;
                cantidadAdministrativos = cantidadAdministrativos + 1;
                return true;
            }
            return false;
        }

        // Método para buscar por ID
        public Administrativo BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadAdministrativos; i = i + 1)
            {
                if (administrativos[i].GetId() == id)
                {
                    return administrativos[i];
                }
            }
            return null;
        }

        // Método para validar login
        public Administrativo ValidarLogin(string usuario, string contrasena)
        {
            for (int i = 0; i < cantidadAdministrativos; i = i + 1)
            {
                if (administrativos[i].ValidarCredenciales(usuario, contrasena))
                {
                    return administrativos[i];
                }
            }
            return null;
        }

        // Método para obtener todos
        public Administrativo[] ObtenerTodos()
        {
            Administrativo[] resultado = new Administrativo[cantidadAdministrativos];
            for (int i = 0; i < cantidadAdministrativos; i = i + 1)
            {
                resultado[i] = administrativos[i];
            }
            return resultado;
        }

        // Método para generar nuevo ID
        public int GenerarNuevoId()
        {
            int maxId = 0;
            for (int i = 0; i < cantidadAdministrativos; i = i + 1)
            {
                if (administrativos[i].GetId() > maxId)
                {
                    maxId = administrativos[i].GetId();
                }
            }
            return maxId + 1;
        }

        // Método para obtener cantidad
        public int ObtenerCantidad()
        {
            return cantidadAdministrativos;
        }
    }
}
