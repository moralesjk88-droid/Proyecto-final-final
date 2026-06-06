using System;
using System.Collections.Generic;
using System.Text;

namespace sistema.logica1
{
    public class GastoFinanciero
    {
        private int idGasto;
        private double monto;

        public int IdGasto
        {
            get { return idGasto; }
            set { if (value >= 0) idGasto = value; }
        }

        public double Monto
        {
            get { return monto; }
            set { if (value >= 0) monto = value; }
        }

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
            get { return string.IsNullOrWhiteSpace(tipoReparacion) ? "No especificada" : tipoReparacion; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3) tipoReparacion = value; }
        }

        public int CantidadReparacion
        {
            get { return cantidadReparacion; }
            set { if (value >= 0) cantidadReparacion = value; }
        }

        public int CantidadPiezas
        {
            get { return cantidadPiezas; }
            set { if (value >= 0) cantidadPiezas = value; }
        }

        public int IdCarro
        {
            get { return idCarro; }
            set { if (value > 0) idCarro = value; }
        }

        public Reparacion(string tipoReparacion, int cantidadReaparacion, int cantidadPiezas, double costoReparacion, int idCarro) : base(costoReparacion)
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
            get { return viaticos; }
            set { if (value >= 0) viaticos = value; }
        }

        public double Instancia
        {
            get { return instancia; }
            set { if (value >= 0) instancia = value; }
        }

        public double Limpieza
        {
            get { return limpieza; }
            set { if (value >= 0) limpieza = value; }
        }

        public int IdVenta
        {
            get { return idVenta; }
            set { if (value > 0) idVenta = value; }
        }

        public GastosAdicionales(double viaticos, double instancia, double limpieza, int idVenta, double montoGasto) : base(montoGasto)
        {
            Viaticos = viaticos;
            Instancia = instancia;
            Limpieza = limpieza;
            IdVenta = idVenta;
        }
    }
}
