using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class GestorPagos
    {
        private Pago[] pagos;
        private int cantidadPagos;
        private int capacidadMaxima;

        // Constructor
        public GestorPagos(int capacidad)
        {
            capacidadMaxima = capacidad;
            pagos = new Pago[capacidadMaxima];
            cantidadPagos = 0;
        }

        // Método para agregar pago
        public bool AgregarPago(Pago pago)
        {
            if (cantidadPagos < capacidadMaxima)
            {
                pagos[cantidadPagos] = pago;
                cantidadPagos = cantidadPagos + 1;
                return true;
            }
            return false;
        }

        // Método para buscar pago por ID
        public Pago BuscarPorId(int id)
        {
            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                if (pagos[i].GetIdPago() == id)
                {
                    return pagos[i];
                }
            }
            return null;
        }

        // Método para buscar pago por consulta
        public Pago BuscarPorConsulta(int idConsulta)
        {
            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                if (pagos[i].GetIdConsulta() == idConsulta)
                {
                    return pagos[i];
                }
            }
            return null;
        }

        // Método para obtener pagos de un paciente
        public Pago[] ObtenerPorPaciente(int idPaciente, GestorConsultas gestorConsultas)
        {
            int contador = 0;
            
            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                Consulta consulta = gestorConsultas.BuscarPorId(pagos[i].GetIdConsulta());
                if (consulta != null && consulta.GetIdPaciente() == idPaciente)
                {
                    contador = contador + 1;
                }
            }

            Pago[] resultado = new Pago[contador];
            int indice = 0;

            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                Consulta consulta = gestorConsultas.BuscarPorId(pagos[i].GetIdConsulta());
                if (consulta != null && consulta.GetIdPaciente() == idPaciente)
                {
                    resultado[indice] = pagos[i];
                    indice = indice + 1;
                }
            }

            return resultado;
        }

        // Método para obtener todos los pagos
        public Pago[] ObtenerTodos()
        {
            Pago[] resultado = new Pago[cantidadPagos];
            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                resultado[i] = pagos[i];
            }
            return resultado;
        }

        // Método para generar nuevo ID
        public int GenerarNuevoId()
        {
            int maxId = 0;
            for (int i = 0; i < cantidadPagos; i = i + 1)
            {
                if (pagos[i].GetIdPago() > maxId)
                {
                    maxId = pagos[i].GetIdPago();
                }
            }
            return maxId + 1;
        }

        // Método para obtener cantidad
        public int ObtenerCantidad()
        {
            return cantidadPagos;
        }
    }
}
