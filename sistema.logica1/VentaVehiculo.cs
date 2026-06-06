using System;
using System.Collections.Generic;
using System.Text;

namespace sistema.logica1
{
    public class VentaVehiculo
    {
        private int idVenta;
        private double precioSubasta;
        private double precioCostoReparacion;
        private double instaciaMantenimiento;
        private double precioFinal;
        private string fechaVenta = "";
        private int idCarro;

        public int IdVenta
        {
            get { return idVenta <= 0 ? 0 : idVenta; }
            set { if (value > 0) idVenta = value; }
        }

        public double PrecioSubasta
        {
            get { return precioSubasta; }
            set { if (value >= 0) precioSubasta = value; }
        }

        public double PrecioCostoReparacion
        {
            get { return precioCostoReparacion; }
            set { if (value >= 0) precioCostoReparacion = value; }
        }

        public double InstanciaMantenimiento
        {
            get { return instaciaMantenimiento; }
            set { if (value >= 0) instaciaMantenimiento = value; }
        }

        public double PrecioFinal
        {
            get { return precioFinal; }
            set { if (value >= 0) precioFinal = value; }
        }

        public string FechaVenta
        {
            get { return fechaVenta; }
            set { if (!string.IsNullOrWhiteSpace(value)) fechaVenta = value; }
        }

        public int IdCarro
        {
            get { return idCarro; }
            set { if (value > 0) idCarro = value; }
        }

        public VentaVehiculo(double precioSubasta, double precioCostoReparacion, double instanciaMantenimiento, double precioFinal, string fechaVenta, int idCarro)
        {
            PrecioSubasta = precioSubasta;
            PrecioCostoReparacion = precioCostoReparacion;
            InstanciaMantenimiento = instanciaMantenimiento;
            PrecioFinal = precioFinal;
            FechaVenta = fechaVenta;
            IdCarro = idCarro;
        }
    }
}
