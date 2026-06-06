using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Text;

namespace Sistema.Logica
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
        public int IdCarro
        {
            get
            {
                return idCarro;
            }
            set
            {
                if (value >= 0)
                    idCarro = value;
                else
                {
                    Console.WriteLine("Error: El IdCarro no puede ser negativo.");

                }
            }
        }
        public string Tipo
        {
            get
            {
                return tipo;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                {
                    tipo = value;
                }
                else
                {
                    Console.WriteLine("Ingreso invalido(Minimo 3 caracteres)");

                }
            }
        }

        public string Marca
        {
            get
            {
                return marca;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                {
                    marca = value;
                }
                else
                {
                    Console.WriteLine("Ingreso invalido(Minimo 3 caracteres)");


                }
            }
        }
        public string Linea
        {
            get
            {
                return linea;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                {
                    linea = value;
                }
                else
                {
                    Console.WriteLine("Ingreso invalido(Minimo 3 caracteres)");


                }
            }
        }
        public int Modelo
        {
            get { return modelo; }
            set
            {
                if (value >= 1950 && value <= DateTime.Now.Year + 1)
                    modelo = value;
                else
                    Console.WriteLine("Modelo inválido. Ingrese un año razonable.");
            }
        }
        public string NoVin
        {
            get { return noVin; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length == 17)
                    noVin = value;
                else
                {
                    Console.WriteLine("El VIN debe tener exactamente 17 caracteres");

                }
            }
        }

        public double CostoInicial
        {
            get
            { return costoInicial; }
            set
            {
                if (value >= 0)
                {
                    costoInicial = value;
                }
                else
                {
                    Console.WriteLine("El costo no puedser negativo");

                }
            }

        }
        public string FechaIngreso
        {
            get { return fechaIngreso; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fechaIngreso = value;
                else
                {
                    Console.WriteLine("La fecha de ingreso no puede estar vacía");

                }
            }
        }
        public string Estado
        {
            get
            {
                return string.IsNullOrWhiteSpace(estado) ? "activo" : estado;

            }

            set
            {
                string valorMin = value.ToLower();
                if (valorMin == "activo" || valorMin == "en reparacion" || valorMin == "finalizado" || valorMin == "entregado")
                    estado = valorMin;
                else
                {
                    Console.WriteLine("Estado inválido. Valores permitidos: activo, en reparacion, finalizado, entregado");

                }
            }

        }

        public int IdDueno
        {
            get
            { return idDueno; }
            set
            {
                if (value > 0)
                    idDueno = value;
                else
                {
                    Console.WriteLine("Error: El IdDueño asociado al vehículo debe ser un ID válido (mayor a 0).");

                }
            }
        }
    }
}
