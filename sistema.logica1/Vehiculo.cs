using System;
using System.Collections.Generic;
using System.Text;

namespace sistema.logica1
{
    public class Vehiculo
    {
        private int idCarro;
        private string tipo = "";
        private string marca = "";
        private string linea = "";
        private int modelo;
        private string noVin = "";
        private double costoInicial;
        private string fechaIngreso = "";
        private string estado = "activo";
        private int idDueno;

  public Vehiculo() { }

        
        public Vehiculo(int idCarro, string tipo, string marca, string linea, int modelo, string noVin, double costoInicial, string fechaIngreso, string estado, int idDueno)
        {
            IdCarro = idCarro;
            Tipo = tipo;
            Marca = marca;
            Linea = linea;
            Modelo = modelo;
            NoVin = noVin;
            CostoInicial = costoInicial;
            FechaIngreso = fechaIngreso;
            Estado = estado;
            IdDueno = idDueno;
        }

        public int IdCarro
        {
            get { return idCarro; }
            set { if (value >= 0) idCarro = value; }
        }

        public string Tipo
        {
            get { return tipo; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3) tipo = value; }
        }

        public string Marca
        {
            get { return marca; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3) marca = value; }
        }

        public string Linea
        {
            get { return linea; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3) linea = value; }
        }
        public int Modelo
        {
            get { return modelo; }
            set
            {
                if (value >= 1950 && value <= DateTime.Now.Year + 1)
                    modelo = value;
            }
        }
        public string NoVin
        {
            get { return noVin; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length == 17) noVin = value; }
        }

        public double CostoInicial
        {
            get { return costoInicial; }
            set { if (value >= 0) costoInicial = value; }
        }

        public string FechaIngreso
        {
            get { return fechaIngreso; }
            set { if (!string.IsNullOrWhiteSpace(value)) fechaIngreso = value; }
        }

        public string Estado
        {
            get { return string.IsNullOrWhiteSpace(estado) ? "activo" : estado; }
            set
            {
                string valorMin = value.ToLower();
                if (valorMin == "activo" || valorMin == "en reparacion" || valorMin == "finalizado" || valorMin == "entregado")
                    estado = valorMin;
            }
        }

        public int IdDueno
        {
            get { return idDueno; }
            set { if (value > 0) idDueno = value; }
        }

        
    }
}
