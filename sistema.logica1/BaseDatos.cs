using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace sistema.logica1
{
    public class BaseDatos
    {
        private string cadenaConexion = "Data Source=YankorSistema.db";
        public bool ProbarConexion()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();

                if (conexion.State == System.Data.ConnectionState.Open)
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("ERROR DE CONEXIÓN: No se pudo establecer el enlace con la base de datos.");
                    return false;
                }
            }
        }
        public void InicializarBaseDatos()
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                var activarFK = conexion.CreateCommand();
                activarFK.CommandText = "PRAGMA foreign_keys = ON;";
                activarFK.ExecuteNonQuery();

                var cmd = conexion.CreateCommand();
                cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Dueno (
                IdDueno INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Dpi TEXT NOT NULL UNIQUE,
                Nit TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Vehiculo(
                IdCarro INTEGER PRIMARY KEY AUTOINCREMENT,
                Tipo TEXT NOT NULL,
                Marca TEXT NOT NULL,
                Linea TEXT NOT NULL,
                Modelo INTEGER NOT NULL,
                NoVin TEXT NOT NULL,
                CostoInicial REAL NOT NULL,
                FechaIngreso TEXT NOT NULL,
                Estado TEXT NOT NULL,
                IdDueno INTEGER NOT NULL,
                FOREIGN KEY (IdDueno) REFERENCES Dueno(IdDueno)
            );

            CREATE TABLE IF NOT EXISTS Reparacion (
                IdGasto INTEGER PRIMARY KEY AUTOINCREMENT,
                Monto REAL NOT NULL,
                TipoReparacion TEXT NOT NULL,
                CantidadReparacion TEXT NOT NULL,
                CantidadPiezas TEXT NOT NULL,
                IdCarro INTEGER NOT NULL,
                FOREIGN KEY (IdCarro) REFERENCES Vehiculo(IdCarro)
            );

            CREATE TABLE IF NOT EXISTS VentaVehiculo (
                IdVenta INTEGER PRIMARY KEY AUTOINCREMENT,
                PrecioSubasta REAL NOT NULL,
                PrecioCostoReparacion REAL NOT NULL, 
                InstanciaMantenimiento REAL NOT NULL,
                PrecioFinal REAL NOT NULL,
                FechaVenta TEXT NOT NULL,
                IdCarro INTEGER NOT NULL,
                FOREIGN KEY (IdCarro) REFERENCES Vehiculo(IdCarro)
            );

            CREATE TABLE IF NOT EXISTS GastosAdicionales (
                IdGasto INTEGER PRIMARY KEY AUTOINCREMENT,
                Monto REAL NOT NULL,
                Viaticos REAL NOT NULL,
                Instancia REAL NOT NULL,
                Limpieza REAL NOT NULL,
                IdVenta INTEGER NOT NULL,
                FOREIGN KEY (IdVenta) REFERENCES VentaVehiculo(IdVenta)
            );";

                cmd.ExecuteNonQuery();
                Console.WriteLine("Base de datos inicializada correctamente de forma limpia.");
            }
        }


        // ==========================================
        // CRUD: DUENO
        // ==========================================
        public void InsertarDueno(Dueno d)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Dueno(Nombre,Dpi,Nit) VALUES (@n,@d,@nit);";
                cmd.Parameters.AddWithValue("@n", d.Nombre);
                cmd.Parameters.AddWithValue("@d", d.Dpi);
                cmd.Parameters.AddWithValue("@nit", d.Nit);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Dueño agregado con éxito.");
            }
        }

        public void ModificarDueno(Dueno d)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Dueno SET Nombre=@n, Dpi=@d, Nit=@nit WHERE IdDueno=@id;";
                cmd.Parameters.AddWithValue("@n", d.Nombre);
                cmd.Parameters.AddWithValue("@d", d.Dpi);
                cmd.Parameters.AddWithValue("@nit", d.Nit);
                cmd.Parameters.AddWithValue("@id", d.IdDueno);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Dueño modificado con éxito.");
            }
        }

        public void EliminarDueno(int id)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Dueno WHERE IdDueno=@id;";
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0) Console.WriteLine("Dueño eliminado.");
                    else Console.WriteLine("ID no encontrado.");
                }
                catch { Console.WriteLine(" No se puede eliminar: el dueño tiene carros asignados."); }
            }
        }

        public void ListarDueno()
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT IdDueno, Nombre, Dpi, Nit FROM Dueno;";
                using (var r = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n=============================================");
                    Console.WriteLine("             LISTADO DE DUEÑOS               ");
                    Console.WriteLine("=============================================");
                    while (r.Read())
                    {
                        Console.WriteLine($"ID: {r.GetInt32(0)} | Nombre: {r.GetString(1)} | DPI: {r.GetString(2)} | NIT: {r.GetString(3)}");
                    }
                    Console.WriteLine("---------------------------------------------");
                }
            }
        }
        public bool ExisteDueno(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Dueno WHERE IdDueno = @id";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    long conteo = (long)comando.ExecuteScalar();

                    if (conteo > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        // ==========================================
        // CRUD: VEHÍCULO
        // ==========================================
        public void InsertarVehiculo(Vehiculo v)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Vehiculo (Tipo, Marca, Linea, Modelo, NoVin, CostoInicial, FechaIngreso, Estado, IdDueno) VALUES (@t, @m, @l, @mod, @v, @c, @f, @e, @idD);";
                cmd.Parameters.AddWithValue("@t", v.Tipo);
                cmd.Parameters.AddWithValue("@m", v.Marca);
                cmd.Parameters.AddWithValue("@l", v.Linea);
                cmd.Parameters.AddWithValue("@mod", v.Modelo);
                cmd.Parameters.AddWithValue("@v", v.NoVin);
                cmd.Parameters.AddWithValue("@c", v.CostoInicial);
                cmd.Parameters.AddWithValue("@f", v.FechaIngreso);
                cmd.Parameters.AddWithValue("@e", v.Estado);
                cmd.Parameters.AddWithValue("@idD", v.IdDueno);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Vehículo registrado con éxito.");
            }
        }

        public void ModificarVehiculo(Vehiculo v)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Vehiculo SET Tipo=@t, Marca=@m, Linea=@l, NoVin=@v, CostoInicial=@c, FechaIngreso=@f, Estado=@e WHERE IdCarro=@id;";
                cmd.Parameters.AddWithValue("@t", v.Tipo);
                cmd.Parameters.AddWithValue("@m", v.Marca);
                cmd.Parameters.AddWithValue("@l", v.Linea);
                cmd.Parameters.AddWithValue("@mod", v.Modelo);
                cmd.Parameters.AddWithValue("@v", v.NoVin);
                cmd.Parameters.AddWithValue("@c", v.CostoInicial);
                cmd.Parameters.AddWithValue("@f", v.FechaIngreso);
                cmd.Parameters.AddWithValue("@e", v.Estado);
                cmd.Parameters.AddWithValue("@id", v.IdCarro);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Vehículo actualizado.");
            }
        }

        public void EliminarVehiculo(int id)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Vehiculo WHERE IdCarro=@id;";
                cmd.Parameters.AddWithValue("@id", id);
                try
                {
                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0) Console.WriteLine("[ÉXITO] Vehículo eliminado de las tablas.");
                    else Console.WriteLine(" ID no encontrado.");
                }
                catch { Console.WriteLine(" No se puede borrar: cuenta con bitácoras o ventas vigentes."); }
            }
        }

        public void ListarVehiculos()
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT IdCarro, Marca, Linea, Modelo, NoVin, CostoInicial, FechaIngreso, Estado, IdDueno FROM Vehiculo;";
                using (var r = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n=================================================================================");
                    Console.WriteLine("                        INVENTARIO DE VEHÍCULOS COMPLETO                         ");
                    Console.WriteLine("=================================================================================");
                    while (r.Read())
                    {
                        Console.WriteLine($" ID Carro: {r.GetInt32(0)} | {r.GetString(1)} {r.GetString(2)} (Modelo: {r.GetInt32(3)})");
                        Console.WriteLine($"   VIN: {r.GetString(4)} | Costo: Q.{r.GetDouble(5):N2} | Ingreso: {r.GetString(6)}");
                        Console.WriteLine($"   Estado: {r.GetString(7)} | ID Dueño: {r.GetInt32(8)}");
                        Console.WriteLine("---------------------------------------------------------------------------------");
                    }
                }
            }
        }

        public bool ExisteVehiculo(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Vehiculo WHERE IdCarro = @id";
                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    long conteo = (long)comando.ExecuteScalar();

                    if (conteo > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        // ==========================================
        // CRUD: REPARACIÓN
        // ==========================================
        public void InsertarReparacion(Reparacion rep)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO Reparacion (Monto, TipoReparacion, CantidadReparacion, CantidadPiezas, IdCarro) VALUES (@m, @t, @cr, @cp, @idC);";
                cmd.Parameters.AddWithValue("@m", rep.Monto);
                cmd.Parameters.AddWithValue("@t", rep.TipoReparacion);
                cmd.Parameters.AddWithValue("@cr", rep.CantidadReparacion);
                cmd.Parameters.AddWithValue("@cp", rep.CantidadPiezas);
                cmd.Parameters.AddWithValue("@idC", rep.IdCarro);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Registro de taller guardado.");
            }
        }

        public void ModificarReparacion(Reparacion rep)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE Reparacion SET Monto=@m, TipoReparacion=@t, CantidadReparacion=@cr, CantidadPiezas=@cp WHERE IdGasto=@id;";
                cmd.Parameters.AddWithValue("@m", rep.Monto);
                cmd.Parameters.AddWithValue("@t", rep.TipoReparacion);
                cmd.Parameters.AddWithValue("@cr", rep.CantidadReparacion);
                cmd.Parameters.AddWithValue("@cp", rep.CantidadPiezas);
                cmd.Parameters.AddWithValue("@id", rep.IdGasto);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Datos de reparación modificados.");
            }
        }

        public void EliminarReparacion(int id)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM Reparacion WHERE IdGasto=@id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Transacción eliminada de la bitácora.");
            }
        }

        public void ListarReparaciones()
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT IdGasto, TipoReparacion, Monto, CantidadReparacion, CantidadPiezas, IdCarro FROM Reparacion;";
                using (var r = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n=================================================================================");
                    Console.WriteLine("                          DETALLE DE GASTOS POR TALLER                           ");
                    Console.WriteLine("=================================================================================");
                    while (r.Read())
                    {
                        Console.WriteLine($" ID Gasto: {r.GetInt32(0)} | Trabajo: {r.GetString(1)} | Costo: Q.{r.GetDouble(2):N2}");
                        Console.WriteLine($"   Reparaciones Realizadas: {r.GetString(3)} | Piezas Usadas: {r.GetString(4)} | Carro ID: {r.GetInt32(5)}");
                        Console.WriteLine("---------------------------------------------------------------------------------");
                    }
                }
            }
        }

        public bool ExisteReparacion(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT COUNT(*) FROM Reparacion WHERE IdGasto = @id";
                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    long conteo = (long)comando.ExecuteScalar();

                    if (conteo > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }

        }

        // ==========================================
        // CRUD: VENTA VEHÍCULO
        // ==========================================
        public void InsertarVenta(VentaVehiculo v)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"INSERT INTO VentaVehiculo 
                    (PrecioSubasta, PrecioCostoReparacion, InstanciaMantenimiento, PrecioFinal, FechaVenta, IdCarro) 
                    VALUES (@ps, @pcr, @im, @pf, @f, @idC);";
                cmd.Parameters.AddWithValue("@ps", v.PrecioSubasta);
                cmd.Parameters.AddWithValue("@pcr", v.PrecioCostoReparacion);
                cmd.Parameters.AddWithValue("@im", v.InstanciaMantenimiento);
                cmd.Parameters.AddWithValue("@pf", v.PrecioFinal);
                cmd.Parameters.AddWithValue("@f", v.FechaVenta);
                cmd.Parameters.AddWithValue("@idC", v.IdCarro);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Venta de vehículo registrada con éxito.");
            }
        }

        public void ModificarVenta(VentaVehiculo v)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"UPDATE VentaVehiculo SET 
                    PrecioSubasta=@ps, PrecioCostoReparacion=@pcr, InstanciaMantenimiento=@im, 
                    PrecioFinal=@pf, FechaVenta=@f WHERE IdVenta=@id;";
                cmd.Parameters.AddWithValue("@ps", v.PrecioSubasta);
                cmd.Parameters.AddWithValue("@pcr", v.PrecioCostoReparacion);
                cmd.Parameters.AddWithValue("@im", v.InstanciaMantenimiento);
                cmd.Parameters.AddWithValue("@pf", v.PrecioFinal);
                cmd.Parameters.AddWithValue("@f", v.FechaVenta);
                cmd.Parameters.AddWithValue("@id", v.IdVenta);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0) Console.WriteLine(" Registro de venta actualizado.");
                else Console.WriteLine(" No se encontró el ID de la venta.");
            }
        }

        public void EliminarVenta(int idVenta)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM VentaVehiculo WHERE IdVenta=@id;";
                cmd.Parameters.AddWithValue("@id", idVenta);
                try
                {
                    int filas = cmd.ExecuteNonQuery();
                    if (filas > 0) Console.WriteLine("Venta eliminada correctamente.");
                    else Console.WriteLine(" ID de venta no encontrado.");
                }
                catch
                {
                    Console.WriteLine(" No se puede eliminar: Esta venta tiene Gastos Adicionales asociados.");
                }
            }
        }

        public void ListarVentas()
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT IdVenta, PrecioSubasta, PrecioCostoReparacion, InstanciaMantenimiento, PrecioFinal, FechaVenta, IdCarro FROM VentaVehiculo;";
                using (var r = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n=================================================================================");
                    Console.WriteLine("                             HISTORIAL DE VENTAS                                 ");
                    Console.WriteLine("=================================================================================");
                    while (r.Read())
                    {
                        Console.WriteLine($" ID Venta: {r.GetInt32(0)} | Subasta: Q.{r.GetDouble(1):N2} | Taller Interno: Q.{r.GetDouble(2):N2} | Predio: Q.{r.GetDouble(3):N2}");
                        Console.WriteLine($"   PRECIO FINAL LIQUIDADO: Q.{r.GetDouble(4):N2} | Fecha Venta: {r.GetString(5)} | Carro ID: {r.GetInt32(6)}");
                        Console.WriteLine("---------------------------------------------------------------------------------");
                    }
                }
            }
        }

        public bool ExisteVenta(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT COUNT (*) FROM VentaVehiculo WHERE IdVenta = @id";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("id", id);
                    long conteo = (long)comando.ExecuteScalar();
                    if (conteo > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

        // ==========================================
        // CRUD: GASTOS ADICIONALES 
        // ==========================================
        public void InsertarGastoAdicional(GastosAdicionales ga)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"INSERT INTO GastosAdicionales 
                    (Monto, Viaticos, Instancia, Limpieza, IdVenta) 
                    VALUES (@m, @v, @i, @l, @idV);";
                cmd.Parameters.AddWithValue("@m", ga.Monto);
                cmd.Parameters.AddWithValue("@v", ga.Viaticos);
                cmd.Parameters.AddWithValue("@i", ga.Instancia);
                cmd.Parameters.AddWithValue("@l", ga.Limpieza);
                cmd.Parameters.AddWithValue("@idV", ga.IdVenta);
                cmd.ExecuteNonQuery();
                Console.WriteLine(" Gastos adicionales de logística guardados.");
            }
        }

        public void ModificarGastoAdicional(GastosAdicionales ga)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"UPDATE GastosAdicionales SET 
                    Monto=@m, Viaticos=@v, Instancia=@i, Limpieza=@l WHERE IdGasto=@id;";
                cmd.Parameters.AddWithValue("@m", ga.Monto);
                cmd.Parameters.AddWithValue("@v", ga.Viaticos);
                cmd.Parameters.AddWithValue("@i", ga.Instancia);
                cmd.Parameters.AddWithValue("@l", ga.Limpieza);
                cmd.Parameters.AddWithValue("@id", ga.IdGasto);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0) Console.WriteLine("[ÉXITO] Gastos adicionales actualizados.");
                else Console.WriteLine(" ID de gasto no encontrado.");
            }
        }

        public void EliminarGastoAdicional(int idGasto)
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM GastosAdicionales WHERE IdGasto=@id;";
                cmd.Parameters.AddWithValue("@id", idGasto);

                int filas = cmd.ExecuteNonQuery();
                if (filas > 0) Console.WriteLine(" Registro de gasto eliminado.");
                else Console.WriteLine("ID no encontrado.");
            }
        }

        public void ListarGastosAdicionales()
        {
            using (var con = new SqliteConnection(cadenaConexion))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT IdGasto, Monto, Viaticos, Instancia, Limpieza, IdVenta FROM GastosAdicionales;";
                using (var r = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n=================================================================================");
                    Console.WriteLine("                    BITÁCORA DETALLADA DE GASTOS ADICIONALES                     ");
                    Console.WriteLine("=================================================================================");
                    while (r.Read())
                    {
                        int idGasto = r.GetInt32(0);
                        double montoTotal = r.GetDouble(1);
                        double viaticos = r.GetDouble(2);
                        double instancia = r.GetDouble(3);
                        double limpieza = r.GetDouble(4);
                        int idVenta = r.GetInt32(5);

                        Console.WriteLine($" Gasto ID: {idGasto} |  Asociado a Venta ID: {idVenta}");
                        Console.WriteLine($"   Limpieza (Car Wash): Q.{limpieza:N2}");
                        Console.WriteLine($"   Instancia (Predio):  Q.{instancia:N2}");
                        Console.WriteLine($"   Viáticos (Traslado): Q.{viaticos:N2}");
                        Console.WriteLine($"   MONTO TOTAL EXTRA: Q.{montoTotal:N2}");
                        Console.WriteLine("---------------------------------------------------------------------------------");
                    }
                }
            }

        }
        public bool ExisteGastoAdicional(int id)
        {
            using (var conexion = new SqliteConnection(cadenaConexion))
            {
                conexion.Open();
                string consulta = "SELECT COUNT (*) FROM GastosAdicionales WHERE IdGasto = @id";

                using (var comando = new SqliteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("id", id);
                    long conteo = (long)comando.ExecuteScalar();
                    if (conteo > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
            }
        }

    }
}


