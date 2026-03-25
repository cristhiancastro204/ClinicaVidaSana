using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class GestorMedicos
    {
        private Medico[] medicos;
        private int cantidadMedicos;
        private int capacidadMaxima;

        // Constructor
        public GestorMedicos(int capacidad)
        {
            capacidadMaxima = capacidad;
            medicos = new Medico[capacidadMaxima];
            cantidadMedicos = 0;
        }

        // Método para agregar médico
        public bool AgregarMedico(Medico medico)
        {
            if (cantidadMedicos < capacidadMaxima)
            {
                medicos[cantidadMedicos] = medico;
                cantidadMedicos = cantidadMedicos + 1;
                return true;
            }
            return false;
        }

        // Método para buscar médico por ID
        public Medico BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                if (medicos[i].GetId() == id)
                {
                    return medicos[i];
                }
            }
            return null;
        }

        // Método para buscar médicos por especialidad
        public Medico[] BuscarPorEspecialidad(string especialidad)
        {
            // Contar cuántos médicos tienen esa especialidad
            int contador = 0;
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                if (medicos[i].GetEspecialidad().ToLower() == especialidad.ToLower())
                {
                    contador = contador + 1;
                }
            }

            // Crear array con el tamaño correcto
            Medico[] resultado = new Medico[contador];
            int indice = 0;

            // Llenar el array
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                if (medicos[i].GetEspecialidad().ToLower() == especialidad.ToLower())
                {
                    resultado[indice] = medicos[i];
                    indice = indice + 1;
                }
            }

            return resultado;
        }

        // Método para obtener todos los médicos
        public Medico[] ObtenerTodos()
        {
            Medico[] resultado = new Medico[cantidadMedicos];
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                resultado[i] = medicos[i];
            }
            return resultado;
        }

        // Método para obtener todas las especialidades únicas
        public string[] ObtenerEspecialidades()
        {
            string[] especialidadesTemp = new string[cantidadMedicos];
            int cantidadEspecialidades = 0;

            // Recolectar especialidades únicas
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                string especialidad = medicos[i].GetEspecialidad();
                bool existe = false;

                for (int j = 0; j < cantidadEspecialidades; j = j + 1)
                {
                    if (especialidadesTemp[j] == especialidad)
                    {
                        existe = true;
                        break;
                    }
                }

                if (!existe)
                {
                    especialidadesTemp[cantidadEspecialidades] = especialidad;
                    cantidadEspecialidades = cantidadEspecialidades + 1;
                }
            }

            // Crear array del tamaño correcto
            string[] resultado = new string[cantidadEspecialidades];
            for (int i = 0; i < cantidadEspecialidades; i = i + 1)
            {
                resultado[i] = especialidadesTemp[i];
            }

            return resultado;
        }

        // Método para generar nuevo ID
        public int GenerarNuevoId()
        {
            int maxId = 0;
            for (int i = 0; i < cantidadMedicos; i = i + 1)
            {
                if (medicos[i].GetId() > maxId)
                {
                    maxId = medicos[i].GetId();
                }
            }
            return maxId + 1;
        }

        // Método para obtener cantidad
        public int ObtenerCantidad()
        {
            return cantidadMedicos;
        }
    }
}
