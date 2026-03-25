using System;
using ClinicaVidaSana.Dominio;

namespace ClinicaVidaSana.Datos
{
    public class CargaDatos
    {
        public static void CargarDatosIniciales(
            GestorPacientes gestorPacientes,
            GestorMedicos gestorMedicos,
            GestorAdministrativos gestorAdministrativos,
            GestorConsultas gestorConsultas,
            GestorPagos gestorPagos)
        {
            // Cargar 2 administrativos
            Administrativo admin1 = new Administrativo(1, "Ana", "García", "45678901", 
                "ana.garcia@clinicavidasana.com", "admin123");
            Administrativo admin2 = new Administrativo(2, "Carlos", "Rodríguez", "45678902", 
                "carlos.rodriguez@clinicavidasana.com", "admin456");
            
            gestorAdministrativos.AgregarAdministrativo(admin1);
            gestorAdministrativos.AgregarAdministrativo(admin2);

            // Cargar 5 médicos con diferentes especialidades
            //Lunes, Martes, Miércoles, Jueves, Viernes, Sábado, Domingo
            Medico medico1 = new Medico(1, "María", "López", "Clínica Médica", "MN12345",
                "maria.lopez@clinicavidasana.com", "medico123",
                "Lunes, Martes, Miércoles, Jueves, Viernes", "09:00-12:00, 14:00-17:00");
            
            Medico medico2 = new Medico(2, "Juan", "Pérez", "Pediatría", "MN23456",
                "juan.perez@clinicavidasana.com", "medico456",
                "Lunes, Martes, Miércoles, Jueves, Viernes", "10:00-13:00, 15:00-18:00");
            
            Medico medico3 = new Medico(3, "Laura", "Martínez", "Dermatología", "MN34567",
                "laura.martinez@clinicavidasana.com", "medico789",
                "Lunes, Martes, Miércoles, Jueves, Viernes", "08:00-12:00");
            
            Medico medico4 = new Medico(4, "Roberto", "González", "Traumatología", "MN45678",
                "roberto.gonzalez@clinicavidasana.com", "medico321",
                "Lunes, Martes, Miércoles, Jueves, Viernes", "09:00-13:00, 14:00-17:00");
            
            Medico medico5 = new Medico(5, "Sofia", "Fernández", "Cardiología", "MN56789",
                "sofia.fernandez@clinicavidasana.com", "medico654",
                "Lunes, Martes, Miércoles, Jueves, Viernes", "10:00-14:00");

            gestorMedicos.AgregarMedico(medico1);
            gestorMedicos.AgregarMedico(medico2);
            gestorMedicos.AgregarMedico(medico3);
            gestorMedicos.AgregarMedico(medico4);
            gestorMedicos.AgregarMedico(medico5);

            // Cargar 10 pacientes
            Paciente paciente1 = new Paciente(1, "Pedro", "Silva", "12345678",
                new DateTime(1980, 5, 15), "099123456", "pedro.silva@email.com",
                "ASSE", "paciente123");
            
            Paciente paciente2 = new Paciente(2, "Lucía", "Torres", "23456789",
                new DateTime(1992, 8, 22), "099234567", "lucia.torres@email.com",
                "Médica Uruguaya", "paciente456");
            
            Paciente paciente3 = new Paciente(3, "Miguel", "Ramírez", "34567890",
                new DateTime(1975, 3, 10), "099345678", "miguel.ramirez@email.com",
                "", "paciente789");
            
            Paciente paciente4 = new Paciente(4, "Carmen", "Benítez", "45678901",
                new DateTime(1988, 11, 5), "099456789", "carmen.benitez@email.com",
                "CASMU", "paciente321");
            
            Paciente paciente5 = new Paciente(5, "Diego", "Acosta", "56789012",
                new DateTime(1995, 7, 18), "099567890", "diego.acosta@email.com",
                "ASSE", "paciente654");
            
            Paciente paciente6 = new Paciente(6, "Valentina", "Castro", "67890123",
                new DateTime(2000, 2, 28), "099678901", "valentina.castro@email.com",
                "Blue Cross", "paciente987");
            
            Paciente paciente7 = new Paciente(7, "Andrés", "Méndez", "78901234",
                new DateTime(1982, 9, 14), "099789012", "andres.mendez@email.com",
                "", "paciente147");
            
            Paciente paciente8 = new Paciente(8, "Isabella", "Vega", "89012345",
                new DateTime(1990, 12, 3), "099890123", "isabella.vega@email.com",
                "Médica Uruguaya", "paciente258");
            
            Paciente paciente9 = new Paciente(9, "Mateo", "Rojas", "90123456",
                new DateTime(1978, 4, 25), "099901234", "mateo.rojas@email.com",
                "CASMU", "paciente369");
            
            Paciente paciente10 = new Paciente(10, "Camila", "Morales", "01234567",
                new DateTime(1993, 6, 7), "099012345", "camila.morales@email.com",
                "ASSE", "paciente741");

            gestorPacientes.AgregarPaciente(paciente1);
            gestorPacientes.AgregarPaciente(paciente2);
            gestorPacientes.AgregarPaciente(paciente3);
            gestorPacientes.AgregarPaciente(paciente4);
            gestorPacientes.AgregarPaciente(paciente5);
            gestorPacientes.AgregarPaciente(paciente6);
            gestorPacientes.AgregarPaciente(paciente7);
            gestorPacientes.AgregarPaciente(paciente8);
            gestorPacientes.AgregarPaciente(paciente9);
            gestorPacientes.AgregarPaciente(paciente10);

            // Cargar 5 consultas agendadas (con fechas futuras)
            DateTime hoy = DateTime.Now;
            
            Consulta consulta1 = new Consulta(1, 1, 1, hoy.AddDays(2), "09:00", "Agendada");
            Consulta consulta2 = new Consulta(2, 2, 2, hoy.AddDays(3), "10:00", "Agendada");
            Consulta consulta3 = new Consulta(3, 3, 3, hoy.AddDays(4), "08:00", "Agendada");
            Consulta consulta4 = new Consulta(4, 4, 4, hoy.AddDays(5), "09:00", "Agendada");
            Consulta consulta5 = new Consulta(5, 5, 5, hoy.AddDays(6), "10:00", "Agendada");

            gestorConsultas.AgregarConsulta(consulta1);
            gestorConsultas.AgregarConsulta(consulta2);
            gestorConsultas.AgregarConsulta(consulta3);
            gestorConsultas.AgregarConsulta(consulta4);
            gestorConsultas.AgregarConsulta(consulta5);

            // Cargar 2 pagos realizados (de consultas pasadas)
            Consulta consultaPagada1 = new Consulta(6, 6, 1, hoy.AddDays(-10), "14:00", "Realizada");
            Consulta consultaPagada2 = new Consulta(7, 7, 2, hoy.AddDays(-5), "15:00", "Realizada");
            
            gestorConsultas.AgregarConsulta(consultaPagada1);
            gestorConsultas.AgregarConsulta(consultaPagada2);

            Pago pago1 = new Pago(1, 6, hoy.AddDays(-10), 1500.00m, "Efectivo");
            Pago pago2 = new Pago(2, 7, hoy.AddDays(-5), 1800.00m, "Débito");

            gestorPagos.AgregarPago(pago1);
            gestorPagos.AgregarPago(pago2);
        }
    }
}
