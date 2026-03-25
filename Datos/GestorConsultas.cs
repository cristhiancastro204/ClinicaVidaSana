using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class GestorConsultas
    {
        private Consulta[] consultas;
        private int cantidadConsultas;
        private int capacidadMaxima;

        // Constructor
        public GestorConsultas(int capacidad)
        {
            capacidadMaxima = capacidad;
            consultas = new Consulta[capacidadMaxima];
            cantidadConsultas = 0;
        }

        // Método para agregar consulta
        public bool AgregarConsulta(Consulta consulta)
        {
            if (cantidadConsultas < capacidadMaxima)
            {
                consultas[cantidadConsultas] = consulta;
                cantidadConsultas = cantidadConsultas + 1;
                return true;
            }
            return false;
        }

        // Método para buscar consulta por ID
        public Consulta BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdConsulta() == id)
                {
                    return consultas[i];
                }
            }
            return null;
        }

        // Método para obtener consultas de un paciente
        public Consulta[] ObtenerPorPaciente(int idPaciente)
        {
            int contador = 0;
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdPaciente() == idPaciente)
                {
                    contador = contador + 1;
                }
            }

            Consulta[] resultado = new Consulta[contador];
            int indice = 0;

            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdPaciente() == idPaciente)
                {
                    resultado[indice] = consultas[i];
                    indice = indice + 1;
                }
            }

            return resultado;
        }

        // Método para obtener consultas de un médico
        public Consulta[] ObtenerPorMedico(int idMedico)
        {
            int contador = 0;
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdMedico() == idMedico)
                {
                    contador = contador + 1;
                }
            }

            Consulta[] resultado = new Consulta[contador];
            int indice = 0;

            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdMedico() == idMedico)
                {
                    resultado[indice] = consultas[i];
                    indice = indice + 1;
                }
            }

            return resultado;
        }

        // Método para verificar si hay conflicto de horario
        public bool ExisteConflictoHorario(int idMedico, DateTime fecha, string hora)
        {
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdMedico() == idMedico && 
                    consultas[i].EstaAgendada() &&
                    consultas[i].GetFechaConsulta().Date == fecha.Date &&
                    consultas[i].GetHoraConsulta() == hora)
                {
                    return true;
                }
            }
            return false;
        }

        // Método para verificar si paciente ya tiene consulta con médico ese día
        public bool PacienteTieneConsultaMismoDia(int idPaciente, int idMedico, DateTime fecha)
        {
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdPaciente() == idPaciente &&
                    consultas[i].GetIdMedico() == idMedico &&
                    consultas[i].EstaAgendada() &&
                    consultas[i].GetFechaConsulta().Date == fecha.Date)
                {
                    return true;
                }
            }
            return false;
        }

        // Método para contar consultas agendadas de un médico en una fecha
        public int ContarConsultasMedicoDia(int idMedico, DateTime fecha)
        {
            int contador = 0;
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdMedico() == idMedico &&
                    consultas[i].EstaAgendada() &&
                    consultas[i].GetFechaConsulta().Date == fecha.Date)
                {
                    contador = contador + 1;
                }
            }
            return contador;
        }

        // Método para obtener todas las consultas
        public Consulta[] ObtenerTodas()
        {
            Consulta[] resultado = new Consulta[cantidadConsultas];
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                resultado[i] = consultas[i];
            }
            return resultado;
        }

        // Método para generar nuevo ID
        public int GenerarNuevoId()
        {
            int maxId = 0;
            for (int i = 0; i < cantidadConsultas; i = i + 1)
            {
                if (consultas[i].GetIdConsulta() > maxId)
                {
                    maxId = consultas[i].GetIdConsulta();
                }
            }
            return maxId + 1;
        }

        // Método para obtener cantidad
        public int ObtenerCantidad()
        {
            return cantidadConsultas;
        }
    }
}
