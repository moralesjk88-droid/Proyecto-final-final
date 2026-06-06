using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Logica
{
    internal class REparacion
    {
        public class GastoFinanciero
        {
            private int idGasto;
            private double monto;

            public int IdGasto
            {
                get { return idGasto; }
                set
                {
                    if (value >= 0)
                        idGasto = value;
                    else
                    {
                        Console.WriteLine("IdGasto inválido.");

                    }
                }
            }
            public double Monto
            {
                get { return monto; }
                set
                {
                    if (value >= 0)
                    {
                        monto = value;
                    }
                    else
                    {
                        Console.WriteLine("El monto no puede ser negativo");

                    }
                }
            }
            public GastoFinanciero() { }
            public GastoFinanciero(double monto)
            {
                this.Monto = monto;
            }
        }

        // clase reparacion***************************
        public class Reparacion : GastoFinanciero
        {
            private string tipoReparacion = "";
            private int cantidadReparacion = 0;
            private int cantidadPiezas = 0;
            private int idCarro;

            public string TipoReparacion
            {
                get
                {
                    if (string.IsNullOrWhiteSpace(tipoReparacion))
                    {
                        return "No especificada";
                    }
                    return tipoReparacion;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                    {
                        tipoReparacion = value;

                    }
                    else
                    {
                        Console.WriteLine("Ingreso invalido en TipoReparacion (Minimo 3 caracteres)");


                    }

                }
            }

            public int CantidadReparacion
            {
                get { return cantidadReparacion; }
                set
                {
                    if (value >= 0)
                        cantidadReparacion = value;
                    else
                        Console.WriteLine("La cantidad de reparación no puede ser negativa");
                }
            }

            public int CantidadPiezas
            {
                get { return cantidadPiezas; }
                set
                {
                    if (value >= 0)
                        cantidadPiezas = value;
                    else
                        Console.WriteLine("La cantidad de piezas no puede ser negativa");
                }
            }

            public int IdCarro
            {
                get
                {
                    return idCarro;
                }
                set
                {
                    if (value > 0)
                        idCarro = value;
                    else
                    {
                        Console.WriteLine("Error: Una reparación requiere un IdCarro válido.");

                    }
                }
            }
            public Reparacion() { }
            public Reparacion(string tipoReparacion, int cantidadReaparacion,
                int cantidadPiezas, double costoReparacion, int idCarro) : base(costoReparacion)
            {
                TipoReparacion = tipoReparacion;
                CantidadReparacion = cantidadReaparacion;
                CantidadPiezas = cantidadPiezas;
                IdCarro = idCarro;
            }

        }

        //******* clase gastos adicionales*********
        public class GastosAdicionales : GastoFinanciero
        {
            private double viaticos;
            private double instancia;
            private double limpieza;
            private int idVenta;

            public double Viaticos
            {
                get
                {

                    return viaticos;
                }
                set
                {
                    if (value >= 0)
                        viaticos = value;
                    else
                    {
                        Console.WriteLine("Los viáticos no pueden ser negativos");


                    }
                }
            }

            public double Instancia
            {
                get
                {

                    return instancia;
                }
                set
                {
                    if (value >= 0)
                        instancia = value;
                    else
                    {
                        Console.WriteLine("El costo de instancia no puede ser negativo");

                    }
                }
            }

            public double Limpieza
            {
                get
                {
                    return limpieza;
                }
                set
                {
                    if (value >= 0)
                        limpieza = value;
                    else
                    {

                        Console.WriteLine("El costo de limpieza no puede ser negativo");

                    }
                }
            }
            public int IdVenta
            {
                get { return idVenta; }
                set
                {
                    if (value > 0)
                        idVenta = value;
                    else
                    {
                        Console.WriteLine("Error: El IdVenta asignado a los gastos adicionales debe ser mayor a 0.");

                    }
                }
            }
            public GastosAdicionales() { }
            public GastosAdicionales(double viaticos, double instancia, double limpieza, int idVenta, double montoGasto)
                : base(montoGasto)
            {
                Viaticos = viaticos;
                Instancia = instancia;
                Limpieza = limpieza;
                IdVenta = idVenta;
            }
        }

    }
}
