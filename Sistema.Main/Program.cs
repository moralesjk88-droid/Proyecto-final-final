using System;
using sistema.logica1;
class Program
{
    static void Main()
    {
        BaseDatos bd = new BaseDatos();
        Console.WriteLine("===============================================");
        Console.WriteLine("            SISTEMA CENTRO AUTOMOTRIZ          ");
        Console.WriteLine("===============================================");
        Console.WriteLine("Comprobando conexión con la base de datos...");

        if (bd.ProbarConexion())
        {
            Console.WriteLine("CONEXIÓN ESTABLECIDA CORRECTAMENTE");
            bd.InicializarBaseDatos();
            Console.WriteLine("Presione cualquier tecla para ingresar al menú");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("No se puede conectar a la base de datos");
            Console.WriteLine("Presione cualquier tecla para salir");
            Console.ReadKey();
            return;
        }

        string opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===============================================");
            Console.WriteLine("                    MENÚ PRINCIPAL              ");
            Console.WriteLine("===============================================");
            Console.WriteLine("1. Control de Dueños ");
            Console.WriteLine("2. Inventario de Vehículos");
            Console.WriteLine("3. Bitácora de Reparación ");
            Console.WriteLine("4. Registro de Ventas");
            Console.WriteLine("5. Gastos Adicionales");
            Console.WriteLine("6. SALIR");
            Console.WriteLine("===============================================");

            opcion = LeerOpcionMenu("Seleccione una opción (1-6): ", 1, 6);

            switch (opcion)
            {
                case "1":
                    MenuDuenos(bd);
                    break;
                case "2":
                    MenuVehiculos(bd);
                    break;
                case "3":
                    MenuReparaciones(bd);
                    break;
                case "4":
                    MenuVentas(bd);
                    break;
                case "5":
                    MenuGastosAdicionales(bd);
                    break;
                case "6":
                    Console.WriteLine("\n¡Gracias por utilizar el sistema! Saliendo...");
                    Console.ReadKey();
                    break;
            }
        }
        while (opcion != "6");
    }

    // ********* SUB-MENÚ: CONTROL DE DUEÑOS ////////////
    static void MenuDuenos(BaseDatos bd)
    {
        string op;
        do
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("                CONTROL DE DUEÑOS             ");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Registrar Nuevo Dueño");
            Console.WriteLine("2. Mostrar Listado de Dueños");
            Console.WriteLine("3. Modificar Datos de Dueño");
            Console.WriteLine("4. Eliminar Dueño");
            Console.WriteLine("5. Volver al Menú Principal");
            Console.WriteLine("=============================================");

            op = LeerOpcionMenu("Seleccione una opción (1-5): ", 1, 5);

            switch (op)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- REGISTRAR DUEÑO ---");
                    string nombre = LeerCadenaObligatoria("Nombre completo: ", 3);
                    string dpi = LeerCadenaNumericaExacta("DPI (13 dígitos numéricos): ", 13);
                    string nit = LeerCadenaNumericaExacta("NIT (9 dígitos numéricos): ", 9);

                    Dueno nuevo = new Dueno( nombre, dpi, nit);
                    bd.InsertarDueno(nuevo);
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("--- LISTADO DE DUEÑOS REGISTRADOS ---");
                    bd.ListarDueno();
                    Console.WriteLine("\nPresione cualquier tecla para regresar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    bd.ListarDueno();
                    int idMod = LeerEnteroPositivo("\nIngrese el ID del dueño que desea modificar: ");

                    if (bd.ExisteDueno(idMod) == true)
                    {
                        string nuevoNombre = LeerCadenaObligatoria("Nuevo Nombre: ", 3);
                        string nuevoDpi = LeerCadenaNumericaExacta("Nuevo DPI: ", 13);
                        string nuevoNit = LeerCadenaNumericaExacta("Nuevo NIT: ", 9);

                        Dueno modificado = new Dueno( nuevoNombre, nuevoDpi, nuevoNit);
                        modificado.IdDueno = idMod;
                        bd.ModificarDueno(modificado);
                    }
                    else
                    {
                        Console.WriteLine($"El ID {idMod} no existe en el sistema.");
                    }

                    Console.WriteLine("\nPresione cualquier tecla para continuar");
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    bd.ListarDueno();
                    int idEli = LeerEnteroPositivo("\nIngrese el ID del dueño que desea eliminar: ");
                    if (bd.ExisteDueno(idEli) == true)
                    {
                        bd.EliminarDueno(idEli);
                    }
                    else
                    {
                        Console.WriteLine($"\nEl ID {idEli} no existe en el sistema. No se puede eliminar.");
                    }

                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine("\nRegresando al Menú Principal...");
                    break;
            }
        } while (op != "5");
    }

    // ******************* SUB-MENÚ: INVENTARIO DE VEHÍCULOS ****************
    static void MenuVehiculos(BaseDatos bd)
    {
        string op;
        do
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("           INVENTARIO DE VEHÍCULOS           ");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Registrar Ingreso de Vehículo");
            Console.WriteLine("2. Ver Inventario Completo");
            Console.WriteLine("3. Modificar Datos de Vehículo");
            Console.WriteLine("4. Eliminar Vehículo");
            Console.WriteLine("5. Volver al Menú Principal");
            Console.WriteLine("=============================================");

            op = LeerOpcionMenu("Seleccione una opción (1-5): ", 1, 5);

            switch (op)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- REGISTRAR VEHÍCULO ---");
                    bd.ListarDueno();
                    int idD = LeerEnteroPositivo("\nIngrese el ID del Dueño asociado de la lista anterior: ");

                    if (bd.ExisteDueno(idD) == true)
                    {
                        Console.WriteLine("\nID DUEÑO VÁLIDO. Proceda con los datos del vehículo:");
                        string tipo = LeerCadenaObligatoria("Tipo de vehículo (Sedán, Pickup, Camioneta): ", 3);
                        string marca = LeerCadenaObligatoria("Marca: ", 2);
                        string linea = LeerCadenaObligatoria("Línea: ", 2);
                        int modelo = LeerEnteroPositivo("Año / Modelo (Ej: 2018): ");
                        string vin = LeerCadenaObligatoria("No. VIN (17 caracteres): ", 17);
                        double costo = LeerDecimalPositivo("Costo Inicial (Subasta/Compra): Q.");
                        string fecha = LeerFechaObligatoria("Fecha Ingreso (DD/MM/AAAA): ");
                        string estado = LeerCadenaObligatoria("Estado inicial (activo, en reparacion): ", 5);

                        // Pasamos las variables ordenadas directo a tu constructor
                        Vehiculo nuevo = new Vehiculo(0, marca, linea, tipo, modelo, vin, costo, fecha, estado, idD);
                        bd.InsertarVehiculo(nuevo);
                        Console.WriteLine("Vehículo registrado con éxito.");
                    }
                    else
                    {
                        Console.WriteLine($"\nEl ID de Dueño {idD} no existe. Primero registre al dueño.");
                    }
                    Console.WriteLine("Presione cualquier tecla para regresar al menú principal...");
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("--- INVENTARIO GENERAL ---");
                    bd.ListarVehiculos();
                    Console.WriteLine("\nPresione cualquier tecla para regresar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("--- MODIFICAR VEHÍCULO ---");
                    bd.ListarVehiculos();
                    int idModificar = LeerEnteroPositivo("\nIngrese el ID del vehículo que desea modificar: ");

                    if (bd.ExisteVehiculo(idModificar) == true)
                    {
                        Console.WriteLine("\nID ENCONTRADO Ingrese los nuevos cambios:");
                        string nTipo = LeerCadenaObligatoria("Nuevo Tipo de vehículo: ", 3);
                        string nMarca = LeerCadenaObligatoria("Nueva Marca: ", 2);
                        string nLinea = LeerCadenaObligatoria("Nueva Línea: ", 2);
                        int nModelo = LeerEnteroPositivo("Nuevo Año / Modelo: ");
                        string nVin = LeerCadenaObligatoria("Nuevo VIN: ", 17);
                        double nCosto = LeerDecimalPositivo("Nuevo Costo Inicial: Q.");
                        string nFecha = LeerFechaObligatoria("Nueva Fecha Ingreso (DD/MM/AAAA): ");
                        string nEstado = LeerCadenaObligatoria("Nuevo Estado: ", 5);

                        Vehiculo modificado = new Vehiculo(idModificar, nMarca, nLinea, nTipo, nModelo, nVin, nCosto, nFecha, nEstado, 1);
                        modificado.IdCarro = idModificar;
                        bd.ModificarVehiculo(modificado);
                    }
                    else
                    {
                        Console.WriteLine($"\n El ID de Vehículo {idModificar} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("--- ELIMINAR VEHÍCULO ---");
                    bd.ListarVehiculos();
                    int idEli = LeerEnteroPositivo("\nIngrese el ID del vehículo que desea eliminar: ");

                    if (bd.ExisteVehiculo(idEli) == true)
                    {
                        bd.EliminarVehiculo(idEli);
                    }
                    else
                    {
                        Console.WriteLine($"\n[ERROR] El ID de Vehículo {idEli} no existe. No se puede eliminar.");
                    }
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine("\nRegresando al Menú Principal...");
                    break;
            }
        } while (op != "5");
    }

    // ******************* SUB-MENÚ: BITÁCORA DE REPARACIÓN ****************
    static void MenuReparaciones(BaseDatos bd)
    {
        string op;
        do
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("          BITÁCORA DE REPARACIONES           ");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Registrar Nueva Reparación");
            Console.WriteLine("2. Ver Historial de Reparaciones");
            Console.WriteLine("3. Modificar Estado de Reparación");
            Console.WriteLine("4. Eliminar Registro de Reparación");
            Console.WriteLine("5. Volver al Menú Principal");
            Console.WriteLine("=============================================");

            op = LeerOpcionMenu("Seleccione una opción (1-5): ", 1, 5);

            switch (op)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- REGISTRAR REPARACIÓN ---");
                    bd.ListarVehiculos();
                    int idV = LeerEnteroPositivo("\nIngrese el ID del Vehículo asociado: ");

                    if (bd.ExisteVehiculo(idV))
                    {
                        Console.WriteLine("\n[VEHÍCULO ENCONTRADO] Ingrese los detalles del trabajo:");
                        string descripcion = LeerCadenaObligatoria("Descripción del trabajo (Tipo): ", 3);
                        int cantRep = LeerEnteroPositivo("Cantidad de reparaciones: ");
                        int cantPiezas = LeerEnteroPositivo("Cantidad de piezas a usar: ");
                        double costoTrabajo = LeerDecimalPositivo("Costo total del trabajo: Q.");

                        Reparacion nueva = new Reparacion(descripcion, cantRep, cantPiezas, costoTrabajo, idV);
                        bd.InsertarReparacion(nueva);
                    }
                    else
                    {
                        Console.WriteLine($"\nEl ID de Vehículo {idV} no existe en el sistema.");
                    }
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("--- HISTORIAL GENERAL DE REPARACIONES ---");
                    bd.ListarReparaciones();
                    Console.WriteLine("\nPresione cualquier tecla para regresar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("--- MODIFICAR REPARACIÓN ---");
                    bd.ListarReparaciones();
                    int idModRep = LeerEnteroPositivo("\nIngrese el ID de la reparación que desea modificar: ");

                    if (bd.ExisteReparacion(idModRep))
                    {
                        Console.WriteLine("\nREPARACIÓN ENCONTRADA Ingrese los nuevos datos:");
                        string nDesc = LeerCadenaObligatoria("Nueva Descripción (Tipo): ", 3);
                        int nCantRep = LeerEnteroPositivo("Nueva cantidad de reparaciones: ");
                        int nCantPiezas = LeerEnteroPositivo("Nueva cantidad de piezas: ");
                        double nCosto = LeerDecimalPositivo("Nuevo Costo total: Q.");

                        Reparacion modificado = new Reparacion(nDesc, nCantRep, nCantPiezas, nCosto, 1);
                        modificado.IdGasto = idModRep;
                        bd.ModificarReparacion(modificado);
                    }
                    else
                    {
                        Console.WriteLine($"\n El ID de Reparación {idModRep} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("--- ELIMINAR REPARACIÓN ---");
                    bd.ListarReparaciones();
                    int idEliRep = LeerEnteroPositivo("\nIngrese el ID de la reparación que desea eliminar: ");

                    if (bd.ExisteReparacion(idEliRep))
                    {
                        bd.EliminarReparacion(idEliRep);
                    }
                    else
                    {
                        Console.WriteLine($"\n El ID de Reparación {idEliRep} no existe. No se pudo eliminar.");
                    }
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine("\nRegresando al Menú Principal...");
                    break;
            }
        } while (op != "5");
    }

    // ******************* SUB-MENÚ: REGISTRO DE VENTAS ****************
    static void MenuVentas(BaseDatos bd)
    {
        string op;
        do
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             REGISTRO DE VENTAS              ");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Registrar Nueva Venta");
            Console.WriteLine("2. Ver Historial de Ventas");
            Console.WriteLine("3. Modificar Venta");
            Console.WriteLine("4. Eliminar Registro de Venta");
            Console.WriteLine("5. Volver al Menú Principal");
            Console.WriteLine("=============================================");

            op = LeerOpcionMenu("Seleccione una opción (1-5): ", 1, 5);

            switch (op)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- REGISTRAR VENTA ---");
                    bd.ListarVehiculos();
                    int idV = LeerEnteroPositivo("\nIngrese el ID del Vehículo a vender: ");

                    if (bd.ExisteVehiculo(idV))
                    {
                        bd.ListarDueno();
                        int idC = LeerEnteroPositivo("\nIngrese el ID del Dueño/Comprador: ");

                        if (bd.ExisteDueno(idC))
                        {
                            Console.WriteLine("\nVEHÍCULO ENCONTRADO Complete la información financiera:");
                            double pSubasta = LeerDecimalPositivo("Precio de Subasta / Compra Inicial: Q.");
                            double pCostoRep = LeerDecimalPositivo("Precio Costo total de Reparaciones: Q.");
                            double pInstancia = LeerDecimalPositivo("Costo de Instancia o Mantenimiento en Predio: Q.");
                            double pFinal = LeerDecimalPositivo("PRECIO FINAL DE VENTA: Q.");
                            string fVenta = LeerFechaObligatoria("Fecha de la venta (DD/MM/AAAA): ");

                            VentaVehiculo nuevaVenta = new VentaVehiculo(pSubasta, pCostoRep, pInstancia, pFinal, fVenta, idV);
                            bd.InsertarVenta(nuevaVenta);
                        }
                        else
                        {
                            Console.WriteLine($"\n El ID de Comprador {idC} no existe.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"\n El ID de Vehículo {idV} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("--- HISTORIAL DE VENTAS REALIZADAS ---");
                    bd.ListarVentas();
                    Console.WriteLine("\nPresione cualquier tecla para regresar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("--- MODIFICAR REGISTRO DE VENTA ---");
                    bd.ListarVentas();
                    int idModVenta = LeerEnteroPositivo("\nIngrese el ID de la venta que desea modificar: ");

                    if (bd.ExisteVenta(idModVenta))
                    {
                        Console.WriteLine("\nVENTA ENCONTRADA Ingrese los nuevos valores financieros:");
                        double pSubasta = LeerDecimalPositivo("Nuevo Precio de Subasta: Q.");
                        double pCostoRep = LeerDecimalPositivo("Nuevo Costo de Reparaciones: Q.");
                        double pInstancia = LeerDecimalPositivo("Nuevo Costo de Instancia/Predio: Q.");
                        double pFinal = LeerDecimalPositivo("NUEVO PRECIO FINAL DE VENTA: Q.");
                        string fVenta = LeerFechaObligatoria("Nueva Fecha de la venta (DD/MM/AAAA): ");

                        VentaVehiculo ventaModificada = new VentaVehiculo(pSubasta, pCostoRep, pInstancia, pFinal, fVenta, 1);
                        ventaModificada.IdVenta = idModVenta;

                        bd.ModificarVenta(ventaModificada);
                    }
                    else
                    {
                        Console.WriteLine($"\nEl ID de Venta {idModVenta} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("--- ELIMINAR REGISTRO DE VENTA ---");
                    bd.ListarVentas();
                    int idEliVenta = LeerEnteroPositivo("\nIngrese el ID de la venta que desea eliminar: ");

                    if (bd.ExisteVenta(idEliVenta))
                    {
                        bd.EliminarVenta(idEliVenta);
                    }
                    else
                    {
                        Console.WriteLine($"\nEl ID de Venta {idEliVenta} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine("\nRegresando al Menú Principal...");
                    break;
            }
        } while (op != "5");
    }

    // ******************* SUB-MENÚ: GASTOS ADICIONALES ****************
    static void MenuGastosAdicionales(BaseDatos bd)
    {
        string op;
        do
        {
            Console.Clear();
            Console.WriteLine("=============================================");
            Console.WriteLine("             GASTOS ADICIONALES              ");
            Console.WriteLine("=============================================");
            Console.WriteLine("1. Registrar Gasto Adicional");
            Console.WriteLine("2. Mostrar Listado de Gastos");
            Console.WriteLine("3. Modificar Gasto");
            Console.WriteLine("4. Eliminar Gasto");
            Console.WriteLine("5. Volver al Menú Principal");
            Console.WriteLine("=============================================");

            op = LeerOpcionMenu("Seleccione una opción (1-5): ", 1, 5);

            switch (op)
            {
                case "1":
                    Console.Clear();
                    Console.WriteLine("--- REGISTRAR GASTO ADICIONAL ---");
                    bd.ListarVentas();
                    int idV = LeerEnteroPositivo("\nIngrese el ID de la Venta asociada a este gasto: ");

                    if (bd.ExisteVenta(idV))
                    {
                        Console.WriteLine("\nVENTA ENCONTRADA Desglose los montos de logística:");
                        double viat = LeerDecimalPositivo("Monto por Viáticos / Traslado: Q.");
                        double inst = LeerDecimalPositivo("Monto por Instancia / Parqueo Extra: Q.");
                        double limp = LeerDecimalPositivo("Monto por Limpieza / Car Wash: Q.");

                        double totalGasto = viat + inst + limp;
                        Console.WriteLine($"Monto total extra calculado automáticamente: Q.{totalGasto:N2}");

                        GastosAdicionales nuevoGasto = new GastosAdicionales(viat, inst, limp, idV, totalGasto);
                        bd.InsertarGastoAdicional(nuevoGasto);
                    }
                    else
                    {
                        Console.WriteLine($"\n[ERROR] El ID de Venta {idV} no existe en el sistema.");
                    }
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("--- LISTADO DE GASTOS ADICIONALES ---");
                    bd.ListarGastosAdicionales();
                    Console.WriteLine("\nPresione cualquier tecla para regresar...");
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Clear();
                    Console.WriteLine("--- MODIFICAR GASTO ---");
                    bd.ListarGastosAdicionales();
                    int idModGasto = LeerEnteroPositivo("\nIngrese el ID del gasto que desea modificar: ");

                    if (bd.ExisteGastoAdicional(idModGasto))
                    {
                        Console.WriteLine("\nGASTO ENCONTRADO. Ingrese los nuevos valores:");
                        double viat = LeerDecimalPositivo("Nuevo Monto por Viáticos / Traslado: Q.");
                        double inst = LeerDecimalPositivo("Nuevo Monto por Instancia / Parqueo Extra: Q.");
                        double limp = LeerDecimalPositivo("Nuevo Monto por Limpieza / Car Wash: Q.");

                        double totalGasto = viat + inst + limp;
                        GastosAdicionales modificado = new GastosAdicionales(viat, inst, limp, 1, totalGasto);
                        modificado.IdGasto = idModGasto;

                        bd.ModificarGastoAdicional(modificado);
                    }
                    else
                    {
                        Console.WriteLine($"\nERROR: El ID de Gasto {idModGasto} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Clear();
                    Console.WriteLine("--- ELIMINAR GASTO ---");
                    bd.ListarGastosAdicionales();
                    int idEliGasto = LeerEnteroPositivo("\nIngrese el ID del gasto que desea eliminar: ");

                    if (bd.ExisteGastoAdicional(idEliGasto))
                    {
                        bd.EliminarGastoAdicional(idEliGasto);
                    }
                    else
                    {
                        Console.WriteLine($"\nERROR: El ID de Gasto {idEliGasto} no existe.");
                    }
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine("\nRegresando al Menú Principal...");
                    break;
            }
        } while (op != "5");
    }

    //********************* MÉTODOS DE VALIDACIÓN RÚSTICA ////////////////////
    static string LeerOpcionMenu(string mensaje, int min, int max)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(entrada, out int numero))
            {
                if (numero >= min && numero <= max)
                {
                    return entrada;
                }
            }
            Console.WriteLine($"Entrada inválida. Seleccione un número del {min} al {max}.\n");
        }
    }

    static string LeerCadenaNumericaExacta(string mensaje, int largoRequerido)
    {
        while (true)
        {
            Console.Write(mensaje); 
            string entrada = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(entrada) && entrada.Length == largoRequerido && long.TryParse(entrada, out _))
            {
                return entrada;
            }
            Console.WriteLine($"Ingrese exactamente {largoRequerido} caracteres numéricos, sin letras ni símbolos.");
        }
    }

    static string LeerCadenaObligatoria(string mensaje, int minimoCaracteres)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(entrada) && entrada.Length >= minimoCaracteres)
            {
                return entrada;
            }
            Console.WriteLine($"Campo obligatorio. Ingrese al menos {minimoCaracteres} caracteres.");
        }
    }

    static double LeerDecimalPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out double resultado) && resultado >= 0)
            {
                return resultado;
            }
            Console.WriteLine("Ingrese un monto numérico válido (mayor o igual a cero).");
        }
    }

    static int LeerEnteroPositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int resultado) && resultado >= 0)
            {
                return resultado;
            }
            Console.WriteLine("Ingrese un valor numérico entero válido.");
        }
    }

    static string LeerFechaObligatoria(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(entrada, "dd/MM/yyyy",
                                       System.Globalization.CultureInfo.InvariantCulture,
                                       System.Globalization.DateTimeStyles.None,
                                       out _))
            {
                return entrada;
            }

            Console.WriteLine("Fecha inválida o formato incorrecto. Use estrictamente el formato DD/MM/AAAA (Ej: 15/03/2026).");
        }
    }
}