using System;
using ClinicaVidaSana.Dominio;
using ClinicaVidaSana.Datos;

namespace ClinicaVidaSana.Presentacion
{
    public class Sistema
    {
        private GestorPacientes gestorPacientes;
        private GestorMedicos gestorMedicos;
        private GestorAdministrativos gestorAdministrativos;
        private GestorConsultas gestorConsultas;
        private GestorPagos gestorPagos;
        private Administrativo administrativoActual;

        // Constructor
        public Sistema()
        {
            gestorPacientes = new GestorPacientes(100);
            gestorMedicos = new GestorMedicos(50);
            gestorAdministrativos = new GestorAdministrativos(10);
            gestorConsultas = new GestorConsultas(500);
            gestorPagos = new GestorPagos(500);
            administrativoActual = null;

            // Cargar datos iniciales
            CargaDatos.CargarDatosIniciales(gestorPacientes, gestorMedicos, 
                gestorAdministrativos, gestorConsultas, gestorPagos);
        }

        // Método principal para ejecutar el sistema
        public void Ejecutar()
        {
            MostrarBienvenida();
            
            if (Login())
            {
                bool continuar = true;
                while (continuar)
                {
                    MostrarMenuPrincipal();
                    string opcion = Console.ReadLine();
                    
                    if (opcion == "1")
                    {
                        MenuGestionPacientes();
                    }
                    else if (opcion == "2")
                    {
                        MenuGestionTurnos();
                    }
                    else if (opcion == "3")
                    {
                        MenuGestionPagos();
                    }
                    else if (opcion == "4")
                    {
                        MenuEstadisticas();
                    }
                    else if (opcion == "5")
                    {
                        CambiarContrasena();
                    }
                    else if (opcion == "6")
                    {
                        continuar = false;
                        Console.WriteLine("\n¡Hasta pronto!");
                    }
                    else
                    {
                        Console.WriteLine("\nOpción inválida. Presione Enter para continuar...");
                        Console.ReadLine();
                    }
                }
            }
        }

        private void MostrarBienvenida()
        {
            Console.Clear();
            Console.WriteLine("=====================================================");
            Console.WriteLine("          CLINICA VIDA SANA");
            Console.WriteLine("   Sistema de Gestión de Consultas Médicas");
            Console.WriteLine("=====================================================");
            Console.WriteLine();
        }

        private bool Login()
        {
            Console.WriteLine("=== LOGIN ADMINISTRATIVO ===\n");
            
            Console.Write("Usuario (email): ");
            string usuario = Console.ReadLine();
            
            Console.Write("Contraseña: ");
            string contrasena = Console.ReadLine();
            
            administrativoActual = gestorAdministrativos.ValidarLogin(usuario, contrasena);
            
            if (administrativoActual != null)
            {
                Console.WriteLine("\n¡Bienvenido/a " + administrativoActual.GetNombreCompleto() + "!");
                Console.WriteLine("Presione Enter para continuar...");
                Console.ReadLine();
                return true;
            }
            else
            {
                Console.WriteLine("\nCredenciales incorrectas.");
                return false;
            }
        }

        private void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("=====================================================");
            Console.WriteLine("          MENÚ PRINCIPAL");
            Console.WriteLine("=====================================================");
            Console.WriteLine("Usuario: " + administrativoActual.GetNombreCompleto());
            Console.WriteLine();
            Console.WriteLine("1. Gestión de Pacientes");
            Console.WriteLine("2. Gestión de Turnos");
            Console.WriteLine("3. Gestión de Pagos");
            Console.WriteLine("4. Estadísticas y Reportes");
            Console.WriteLine("5. Cambiar Contraseña");
            Console.WriteLine("6. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
        }

        private void MenuGestionPacientes()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE PACIENTES ===\n");
                Console.WriteLine("1. Registrar nuevo paciente");
                Console.WriteLine("2. Listar pacientes");
                Console.WriteLine("3. Buscar paciente");
                Console.WriteLine("4. Volver");
                Console.Write("\nSeleccione una opción: ");
                
                string opcion = Console.ReadLine();
                
                if (opcion == "1")
                {
                    RegistrarPaciente();
                }
                else if (opcion == "2")
                {
                    ListarPacientes();
                }
                else if (opcion == "3")
                {
                    BuscarPaciente();
                }
                else if (opcion == "4")
                {
                    volver = true;
                }
            }
        }

        private void RegistrarPaciente()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR NUEVO PACIENTE ===\n");
            
            try
            {
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                
                Console.Write("Apellido: ");
                string apellido = Console.ReadLine();
                
                Console.Write("Número de documento: ");
                string documento = Console.ReadLine();
                
                // Verificar si ya existe
                if (gestorPacientes.BuscarPorDocumento(documento) != null)
                {
                    Console.WriteLine("\nYa existe un paciente con ese documento.");
                    Console.ReadLine();
                    return;
                }
                
                Console.Write("Fecha de nacimiento (dd/MM/yyyy): ");
                string fechaStr = Console.ReadLine();
                DateTime fechaNac = DateTime.ParseExact(fechaStr, "dd/MM/yyyy", null);
                
                Console.Write("Teléfono: ");
                string telefono = Console.ReadLine();
                
                Console.Write("Email: ");
                string email = Console.ReadLine();
                
                Console.Write("Obra Social (dejar vacío si no tiene): ");
                string obraSocial = Console.ReadLine();
                
                Console.Write("Contraseña: ");
                string contrasena = Console.ReadLine();
                
                int nuevoId = gestorPacientes.GenerarNuevoId();
                Paciente nuevoPaciente = new Paciente(nuevoId, nombre, apellido, documento,
                    fechaNac, telefono, email, obraSocial, contrasena);
                
                if (gestorPacientes.AgregarPaciente(nuevoPaciente))
                {
                    Console.WriteLine("\n¡Paciente registrado exitosamente!");
                    Console.WriteLine("ID asignado: " + nuevoId);
                }
                else
                {
                    Console.WriteLine("\nError al registrar paciente.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void ListarPacientes()
        {
            Console.Clear();
            Console.WriteLine("=== LISTADO DE PACIENTES ===\n");
            
            Paciente[] pacientes = gestorPacientes.ObtenerOrdenadosAlfabeticamente();
            
            if (pacientes.Length == 0)
            {
                Console.WriteLine("No hay pacientes registrados.");
            }
            else
            {
                for (int i = 0; i < pacientes.Length; i = i + 1)
                {
                    Console.WriteLine(pacientes[i].MostrarInformacion());
                }
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void BuscarPaciente()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR PACIENTE ===\n");
            
            Console.Write("Ingrese documento del paciente: ");
            string documento = Console.ReadLine();
            
            Paciente paciente = gestorPacientes.BuscarPorDocumento(documento);
            
            if (paciente != null)
            {
                Console.WriteLine("\nPaciente encontrado:");
                Console.WriteLine(paciente.MostrarInformacion());
            }
            else
            {
                Console.WriteLine("\nPaciente no encontrado.");
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void MenuGestionTurnos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE TURNOS ===\n");
                Console.WriteLine("1. Ver disponibilidad de médicos");
                Console.WriteLine("2. Agendar consulta");
                Console.WriteLine("3. Cancelar consulta");
                Console.WriteLine("4. Reprogramar consulta");
                Console.WriteLine("5. Historial de consultas de paciente");
                Console.WriteLine("6. Volver");
                Console.Write("\nSeleccione una opción: ");
                
                string opcion = Console.ReadLine();
                
                if (opcion == "1")
                {
                    VerDisponibilidadMedicos();
                }
                else if (opcion == "2")
                {
                    AgendarConsulta();
                }
                else if (opcion == "3")
                {
                    CancelarConsulta();
                }
                else if (opcion == "4")
                {
                    ReprogramarConsulta();
                }
                else if (opcion == "5")
                {
                    HistorialConsultasPaciente();
                }
                else if (opcion == "6")
                {
                    volver = true;
                }
            }
        }

        private void VerDisponibilidadMedicos()
        {
            Console.Clear();
            Console.WriteLine("=== DISPONIBILIDAD DE MÉDICOS ===\n");
            
            Console.WriteLine("1. Ver todos los médicos");
            Console.WriteLine("2. Buscar por especialidad");
            Console.Write("\nSeleccione una opción: ");
            
            string opcion = Console.ReadLine();
            
            if (opcion == "1")
            {
                Medico[] medicos = gestorMedicos.ObtenerTodos();
                Console.WriteLine();
                for (int i = 0; i < medicos.Length; i = i + 1)
                {
                    Console.WriteLine(medicos[i].MostrarInformacion());
                    Console.WriteLine();
                }
            }
            else if (opcion == "2")
            {
                Console.Write("\nIngrese especialidad: ");
                string especialidad = Console.ReadLine();
                
                Medico[] medicos = gestorMedicos.BuscarPorEspecialidad(especialidad);
                
                if (medicos.Length == 0)
                {
                    Console.WriteLine("\nNo hay médicos con esa especialidad.");
                }
                else
                {
                    Console.WriteLine();
                    for (int i = 0; i < medicos.Length; i = i + 1)
                    {
                        Console.WriteLine(medicos[i].MostrarInformacion());
                        Console.WriteLine();
                    }
                }
            }
            
            Console.WriteLine("Presione Enter para continuar...");
            Console.ReadLine();
        }

        private void AgendarConsulta()
        {
            Console.Clear();
            Console.WriteLine("=== AGENDAR CONSULTA ===\n");
            
            try
            {
                Console.Write("ID del Paciente: ");
                int idPaciente = int.Parse(Console.ReadLine());
                
                Paciente paciente = gestorPacientes.BuscarPorId(idPaciente);
                if (paciente == null)
                {
                    Console.WriteLine("\nPaciente no encontrado.");
                    Console.ReadLine();
                    return;
                }
                
                Console.Write("ID del Médico: ");
                int idMedico = int.Parse(Console.ReadLine());
                
                Medico medico = gestorMedicos.BuscarPorId(idMedico);
                if (medico == null)
                {
                    Console.WriteLine("\nMédico no encontrado.");
                    Console.ReadLine();
                    return;
                }
                
                Console.Write("Fecha de consulta (dd/MM/yyyy): ");
                string fechaStr = Console.ReadLine();
                DateTime fechaConsulta = DateTime.ParseExact(fechaStr, "dd/MM/yyyy", null);
                
                // Verificar 24 horas de anticipación
                TimeSpan diferencia = fechaConsulta - DateTime.Now;
                if (diferencia.TotalHours < 24)
                {
                    Console.WriteLine("\nLos turnos deben reservarse con mínimo 24 horas de anticipación.");
                    Console.ReadLine();
                    return;
                }
                
                // Verificar día de atención del médico
                string[] diasSemana = {"Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"};
                string diaSemana = diasSemana[(int)fechaConsulta.DayOfWeek];
                
                if (!medico.AtiendeEnDia(diaSemana))
                {
                    Console.WriteLine("\nEl médico no atiende el día " + diaSemana);
                    Console.WriteLine("Días de atención: " + medico.GetDiasAtencion());
                    Console.ReadLine();
                    return;
                }
                
                Console.Write("Hora de consulta (HH:mm, ej: 09:00): ");
                string hora = Console.ReadLine();
                
                // Verificar conflictos
                if (gestorConsultas.ExisteConflictoHorario(idMedico, fechaConsulta, hora))
                {
                    Console.WriteLine("\nYa existe una consulta agendada en ese horario.");
                    Console.ReadLine();
                    return;
                }
                
                // Verificar si paciente ya tiene consulta ese día con ese médico
                if (gestorConsultas.PacienteTieneConsultaMismoDia(idPaciente, idMedico, fechaConsulta))
                {
                    Console.WriteLine("\nEl paciente ya tiene una consulta con ese médico ese día.");
                    Console.ReadLine();
                    return;
                }
                
                // Verificar máximo de turnos diarios
                int consultasDia = gestorConsultas.ContarConsultasMedicoDia(idMedico, fechaConsulta);
                if (consultasDia >= 6)
                {
                    Console.WriteLine("\nEl médico alcanzó el máximo de 6 turnos para ese día.");
                    Console.ReadLine();
                    return;
                }
                
                int nuevoId = gestorConsultas.GenerarNuevoId();
                Consulta nuevaConsulta = new Consulta(nuevoId, idPaciente, idMedico, 
                    fechaConsulta, hora, "Agendada");
                
                if (gestorConsultas.AgregarConsulta(nuevaConsulta))
                {
                    Console.WriteLine("\n¡Consulta agendada exitosamente!");
                    Console.WriteLine("ID de consulta: " + nuevoId);
                    Console.WriteLine("Paciente: " + paciente.GetNombreCompleto());
                    Console.WriteLine("Médico: Dr/a. " + medico.GetNombreCompleto());
                    Console.WriteLine("Fecha: " + fechaConsulta.ToString("dd/MM/yyyy") + " - " + hora);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void CancelarConsulta()
        {
            Console.Clear();
            Console.WriteLine("=== CANCELAR CONSULTA ===\n");
            
            try
            {
                Console.Write("ID de la consulta: ");
                int idConsulta = int.Parse(Console.ReadLine());
                
                Consulta consulta = gestorConsultas.BuscarPorId(idConsulta);
                
                if (consulta == null)
                {
                    Console.WriteLine("\nConsulta no encontrada.");
                }
                else if (!consulta.EstaAgendada())
                {
                    Console.WriteLine("\nLa consulta no está en estado 'Agendada'.");
                    Console.WriteLine("Estado actual: " + consulta.GetEstadoConsulta());
                }
                else
                {
                    consulta.Cancelar();
                    Console.WriteLine("\n¡Consulta cancelada exitosamente!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void ReprogramarConsulta()
        {
            Console.Clear();
            Console.WriteLine("=== REPROGRAMAR CONSULTA ===\n");
            
            try
            {
                Console.Write("ID de la consulta a reprogramar: ");
                int idConsulta = int.Parse(Console.ReadLine());
                
                Consulta consulta = gestorConsultas.BuscarPorId(idConsulta);
                
                if (consulta == null)
                {
                    Console.WriteLine("\nConsulta no encontrada.");
                    Console.ReadLine();
                    return;
                }
                
                if (!consulta.EstaAgendada())
                {
                    Console.WriteLine("\nSolo se pueden reprogramar consultas agendadas.");
                    Console.ReadLine();
                    return;
                }
                
                Console.WriteLine("\nConsulta actual:");
                Console.WriteLine(consulta.MostrarInformacion());
                
                Console.Write("\nNueva fecha (dd/MM/yyyy): ");
                string fechaStr = Console.ReadLine();
                DateTime nuevaFecha = DateTime.ParseExact(fechaStr, "dd/MM/yyyy", null);
                
                Console.Write("Nueva hora (HH:mm): ");
                string nuevaHora = Console.ReadLine();
                
                // Verificar conflictos con nuevo horario
                if (gestorConsultas.ExisteConflictoHorario(consulta.GetIdMedico(), nuevaFecha, nuevaHora))
                {
                    Console.WriteLine("\nYa existe una consulta en ese horario.");
                    Console.ReadLine();
                    return;
                }
                
                consulta.SetFechaConsulta(nuevaFecha);
                consulta.SetHoraConsulta(nuevaHora);
                
                Console.WriteLine("\n¡Consulta reprogramada exitosamente!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void HistorialConsultasPaciente()
        {
            Console.Clear();
            Console.WriteLine("=== HISTORIAL DE CONSULTAS ===\n");
            
            try
            {
                Console.Write("ID del Paciente: ");
                int idPaciente = int.Parse(Console.ReadLine());
                
                Paciente paciente = gestorPacientes.BuscarPorId(idPaciente);
                if (paciente == null)
                {
                    Console.WriteLine("\nPaciente no encontrado.");
                    Console.ReadLine();
                    return;
                }
                
                Console.WriteLine("\nPaciente: " + paciente.GetNombreCompleto());
                Console.WriteLine("\nConsultas:");
                
                Consulta[] consultas = gestorConsultas.ObtenerPorPaciente(idPaciente);
                
                if (consultas.Length == 0)
                {
                    Console.WriteLine("No hay consultas registradas.");
                }
                else
                {
                    for (int i = 0; i < consultas.Length; i = i + 1)
                    {
                        Medico medico = gestorMedicos.BuscarPorId(consultas[i].GetIdMedico());
                        Console.WriteLine("\n" + consultas[i].MostrarInformacion());
                        if (medico != null)
                        {
                            Console.WriteLine("  Médico: Dr/a. " + medico.GetNombreCompleto() + 
                                            " - " + medico.GetEspecialidad());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void MenuGestionPagos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE PAGOS ===\n");
                Console.WriteLine("1. Registrar pago");
                Console.WriteLine("2. Emitir comprobante");
                Console.WriteLine("3. Consultar pagos de paciente");
                Console.WriteLine("4. Volver");
                Console.Write("\nSeleccione una opción: ");
                
                string opcion = Console.ReadLine();
                
                if (opcion == "1")
                {
                    RegistrarPago();
                }
                else if (opcion == "2")
                {
                    EmitirComprobante();
                }
                else if (opcion == "3")
                {
                    ConsultarPagosPaciente();
                }
                else if (opcion == "4")
                {
                    volver = true;
                }
            }
        }

        private void RegistrarPago()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR PAGO ===\n");
            
            try
            {
                Console.Write("ID de la consulta: ");
                int idConsulta = int.Parse(Console.ReadLine());
                
                Consulta consulta = gestorConsultas.BuscarPorId(idConsulta);
                
                if (consulta == null)
                {
                    Console.WriteLine("\nConsulta no encontrada.");
                    Console.ReadLine();
                    return;
                }
                
                // Verificar si ya existe un pago
                if (gestorPagos.BuscarPorConsulta(idConsulta) != null)
                {
                    Console.WriteLine("\nEsta consulta ya tiene un pago registrado.");
                    Console.ReadLine();
                    return;
                }
                
                Console.Write("Monto: $");
                decimal monto = decimal.Parse(Console.ReadLine());
                
                Console.WriteLine("\nMétodo de pago:");
                Console.WriteLine("1. Efectivo");
                Console.WriteLine("2. Débito");
                Console.WriteLine("3. Crédito");
                Console.Write("Seleccione: ");
                string opcionMetodo = Console.ReadLine();
                
                string metodoPago = "";
                if (opcionMetodo == "1")
                {
                    metodoPago = "Efectivo";
                }
                else if (opcionMetodo == "2")
                {
                    metodoPago = "Débito";
                }
                else if (opcionMetodo == "3")
                {
                    metodoPago = "Crédito";
                }
                else
                {
                    Console.WriteLine("\nMétodo inválido.");
                    Console.ReadLine();
                    return;
                }
                
                int nuevoId = gestorPagos.GenerarNuevoId();
                Pago nuevoPago = new Pago(nuevoId, idConsulta, DateTime.Now, monto, metodoPago);
                
                if (gestorPagos.AgregarPago(nuevoPago))
                {
                    consulta.MarcarComoRealizada();
                    Console.WriteLine("\n¡Pago registrado exitosamente!");
                    Console.WriteLine("ID del pago: " + nuevoId);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void EmitirComprobante()
        {
            Console.Clear();
            Console.WriteLine("=== EMITIR COMPROBANTE ===\n");
            
            try
            {
                Console.Write("ID del pago: ");
                int idPago = int.Parse(Console.ReadLine());
                
                Pago pago = gestorPagos.BuscarPorId(idPago);
                
                if (pago == null)
                {
                    Console.WriteLine("\nPago no encontrado.");
                    Console.ReadLine();
                    return;
                }
                
                Consulta consulta = gestorConsultas.BuscarPorId(pago.GetIdConsulta());
                Paciente paciente = gestorPacientes.BuscarPorId(consulta.GetIdPaciente());
                Medico medico = gestorMedicos.BuscarPorId(consulta.GetIdMedico());
                
                string comprobante = pago.GenerarComprobante(paciente, medico, consulta);
                Console.WriteLine(comprobante);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void ConsultarPagosPaciente()
        {
            Console.Clear();
            Console.WriteLine("=== PAGOS DE PACIENTE ===\n");
            
            try
            {
                Console.Write("ID del Paciente: ");
                int idPaciente = int.Parse(Console.ReadLine());
                
                Paciente paciente = gestorPacientes.BuscarPorId(idPaciente);
                if (paciente == null)
                {
                    Console.WriteLine("\nPaciente no encontrado.");
                    Console.ReadLine();
                    return;
                }
                
                Console.WriteLine("\nPaciente: " + paciente.GetNombreCompleto());
                Console.WriteLine("\nPagos registrados:");
                
                Pago[] pagos = gestorPagos.ObtenerPorPaciente(idPaciente, gestorConsultas);
                
                if (pagos.Length == 0)
                {
                    Console.WriteLine("No hay pagos registrados.");
                }
                else
                {
                    for (int i = 0; i < pagos.Length; i = i + 1)
                    {
                        Console.WriteLine(pagos[i].MostrarInformacion());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void MenuEstadisticas()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== ESTADÍSTICAS Y REPORTES ===\n");
                Console.WriteLine("1. Pacientes ordenados alfabéticamente");
                Console.WriteLine("2. Médicos por especialidad");
                Console.WriteLine("3. Consultas por especialidad");
                Console.WriteLine("4. Ranking de médicos más consultados");
                Console.WriteLine("5. Volver");
                Console.Write("\nSeleccione una opción: ");
                
                string opcion = Console.ReadLine();
                
                if (opcion == "1")
                {
                    ListarPacientesAlfabeticamente();
                }
                else if (opcion == "2")
                {
                    ListarMedicosPorEspecialidad();
                }
                else if (opcion == "3")
                {
                    ConsultasPorEspecialidad();
                }
                else if (opcion == "4")
                {
                    RankingMedicos();
                }
                else if (opcion == "5")
                {
                    volver = true;
                }
            }
        }

        private void ListarPacientesAlfabeticamente()
        {
            Console.Clear();
            Console.WriteLine("=== PACIENTES ORDENADOS ALFABÉTICAMENTE ===\n");
            
            Paciente[] pacientes = gestorPacientes.ObtenerOrdenadosAlfabeticamente();
            
            for (int i = 0; i < pacientes.Length; i = i + 1)
            {
                Console.WriteLine((i + 1) + ". " + pacientes[i].GetNombreCompleto() + 
                                " - DNI: " + pacientes[i].GetNumeroDocumento());
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void ListarMedicosPorEspecialidad()
        {
            Console.Clear();
            Console.WriteLine("=== MÉDICOS POR ESPECIALIDAD ===\n");
            
            string[] especialidades = gestorMedicos.ObtenerEspecialidades();
            
            for (int i = 0; i < especialidades.Length; i = i + 1)
            {
                Console.WriteLine("\n--- " + especialidades[i] + " ---");
                Medico[] medicos = gestorMedicos.BuscarPorEspecialidad(especialidades[i]);
                
                for (int j = 0; j < medicos.Length; j = j + 1)
                {
                    Console.WriteLine("  - Dr/a. " + medicos[j].GetNombreCompleto() + 
                                    " (Matrícula: " + medicos[j].GetMatricula() + ")");
                }
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void ConsultasPorEspecialidad()
        {
            Console.Clear();
            Console.WriteLine("=== CONSULTAS POR ESPECIALIDAD ===\n");
            
            string[] especialidades = gestorMedicos.ObtenerEspecialidades();
            
            for (int i = 0; i < especialidades.Length; i = i + 1)
            {
                int contador = 0;
                Consulta[] consultas = gestorConsultas.ObtenerTodas();
                
                for (int j = 0; j < consultas.Length; j = j + 1)
                {
                    Medico medico = gestorMedicos.BuscarPorId(consultas[j].GetIdMedico());
                    if (medico != null && medico.GetEspecialidad() == especialidades[i])
                    {
                        contador = contador + 1;
                    }
                }
                
                Console.WriteLine(especialidades[i] + ": " + contador + " consultas");
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void RankingMedicos()
        {
            Console.Clear();
            Console.WriteLine("=== RANKING DE MÉDICOS MÁS CONSULTADOS ===\n");
            
            Medico[] medicos = gestorMedicos.ObtenerTodos();
            int[] contadores = new int[medicos.Length];
            
            // Contar consultas por médico
            Consulta[] consultas = gestorConsultas.ObtenerTodas();
            for (int i = 0; i < consultas.Length; i = i + 1)
            {
                for (int j = 0; j < medicos.Length; j = j + 1)
                {
                    if (consultas[i].GetIdMedico() == medicos[j].GetId())
                    {
                        contadores[j] = contadores[j] + 1;
                    }
                }
            }
            
            // Ordenar por cantidad de consultas (burbuja)
            for (int i = 0; i < medicos.Length - 1; i = i + 1)
            {
                for (int j = 0; j < medicos.Length - i - 1; j = j + 1)
                {
                    if (contadores[j] < contadores[j + 1])
                    {
                        int tempContador = contadores[j];
                        contadores[j] = contadores[j + 1];
                        contadores[j + 1] = tempContador;
                        
                        Medico tempMedico = medicos[j];
                        medicos[j] = medicos[j + 1];
                        medicos[j + 1] = tempMedico;
                    }
                }
            }
            
            // Mostrar ranking
            for (int i = 0; i < medicos.Length; i = i + 1)
            {
                Console.WriteLine((i + 1) + ". Dr/a. " + medicos[i].GetNombreCompleto() + 
                                " (" + medicos[i].GetEspecialidad() + ") - " + 
                                contadores[i] + " consultas");
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }

        private void CambiarContrasena()
        {
            Console.Clear();
            Console.WriteLine("=== CAMBIAR CONTRASEÑA ===\n");
            
            Console.Write("Contraseña actual: ");
            string contrasenaActual = Console.ReadLine();
            
            if (administrativoActual.GetContrasena() != contrasenaActual)
            {
                Console.WriteLine("\nContraseña incorrecta.");
            }
            else
            {
                Console.Write("Nueva contraseña: ");
                string nuevaContrasena = Console.ReadLine();
                
                Console.Write("Confirmar nueva contraseña: ");
                string confirmacion = Console.ReadLine();
                
                if (nuevaContrasena == confirmacion)
                {
                    administrativoActual.SetContrasena(nuevaContrasena);
                    Console.WriteLine("\n¡Contraseña cambiada exitosamente!");
                }
                else
                {
                    Console.WriteLine("\nLas contraseñas no coinciden.");
                }
            }
            
            Console.WriteLine("\nPresione Enter para continuar...");
            Console.ReadLine();
        }
    }
}
