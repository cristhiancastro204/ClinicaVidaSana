using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class GestorPacientes
    {
        private Paciente[] pacientes;
        private int cantidadPacientes;
        private int capacidadMaxima;

        // Constructor
        public GestorPacientes(int capacidad)
        {
            capacidadMaxima = capacidad;
            pacientes = new Paciente[capacidadMaxima];
            cantidadPacientes = 0;
        }

        // Método para agregar paciente
        public bool AgregarPaciente(Paciente paciente)
        {
            if (cantidadPacientes < capacidadMaxima)
            {
                pacientes[cantidadPacientes] = paciente;
                cantidadPacientes = cantidadPacientes + 1;
                return true;
            }
            return false;
        }

        // Método para buscar paciente por ID
        public Paciente BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadPacientes; i = i + 1)
            {
                if (pacientes[i].GetId() == id)
                {
                    return pacientes[i];
                }
            }
            return null;
        }

        // Método para buscar paciente por documento
        public Paciente BuscarPorDocumento(string documento)
        {
            for (int i = 0; i < cantidadPacientes; i = i + 1)
            {
                if (pacientes[i].GetNumeroDocumento() == documento)
                {
                    return pacientes[i];
                }
            }
            return null;
        }

        // Método para buscar paciente por email
        public Paciente BuscarPorEmail(string email)
        {
            for (int i = 0; i < cantidadPacientes; i = i + 1)
            {
                if (pacientes[i].GetEmail() == email)
                {
                    return pacientes[i];
                }
            }
            return null;
        }

        // Método para obtener todos los pacientes
        public Paciente[] ObtenerTodos()
        {
            Paciente[] resultado = new Paciente[cantidadPacientes];
            for (int i = 0; i < cantidadPacientes; i = i + 1)
            {
                resultado[i] = pacientes[i];
            }
            return resultado;
        }

        // Método para obtener pacientes ordenados alfabéticamente
        public Paciente[] ObtenerOrdenadosAlfabeticamente()
        {
            Paciente[] resultado = ObtenerTodos();
            
            // Ordenamiento burbuja manual
            for (int i = 0; i < resultado.Length - 1; i = i + 1)
            {
                for (int j = 0; j < resultado.Length - i - 1; j = j + 1)
                {
                    string nombre1 = resultado[j].GetApellido() + resultado[j].GetNombre();
                    string nombre2 = resultado[j + 1].GetApellido() + resultado[j + 1].GetNombre();
                    
                    if (CompararTextos(nombre1, nombre2) > 0)
                    {
                        Paciente temp = resultado[j];
                        resultado[j] = resultado[j + 1];
                        resultado[j + 1] = temp;
                    }
                }
            }
            
            return resultado;
        }

        // Método auxiliar para comparar textos
        private int CompararTextos(string texto1, string texto2)
        {
            texto1 = texto1.ToLower();
            texto2 = texto2.ToLower();
            
            int longitud = texto1.Length < texto2.Length ? texto1.Length : texto2.Length;
            
            for (int i = 0; i < longitud; i = i + 1)
            {
                if (texto1[i] < texto2[i])
                {
                    return -1;
                }
                else if (texto1[i] > texto2[i])
                {
                    return 1;
                }
            }
            
            if (texto1.Length < texto2.Length)
            {
                return -1;
            }
            else if (texto1.Length > texto2.Length)
            {
                return 1;
            }
            
            return 0;
        }

        // Método para generar nuevo ID
        public int GenerarNuevoId()
        {
            int maxId = 0;
            for (int i = 0; i < cantidadPacientes; i = i + 1)
            {
                if (pacientes[i].GetId() > maxId)
                {
                    maxId = pacientes[i].GetId();
                }
            }
            return maxId + 1;
        }

        // Método para obtener cantidad
        public int ObtenerCantidad()
        {
            return cantidadPacientes;
        }
    }
}
