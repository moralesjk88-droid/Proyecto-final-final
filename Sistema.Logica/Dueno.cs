using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Logica
{
    public class Dueno
    {
        private int idDueno;
        private string nombre = "";
        private string dpi = "";
        private string nit = "";

        public int IdDueno
        {
            get
            {
                return idDueno;
            }
            set
            {
                if (value >= 0)
                    idDueno = value;
                else
                {
                    Console.WriteLine("Error: El IdDueño no puede ser negativo para la base de datos.");

                }
            }
        }
        public string Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3)
                    nombre = value;
                else
                {
                    Console.WriteLine("Nombre invalido (minimo 3 caracteres");


                }
            }
        }

        public string Dpi
        {
            get { return dpi; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length == 13 && long.TryParse(value, out _))
                    dpi = value;
                else
                {
                    Console.WriteLine("El DPI debe tener exactamente 13 caracteres numéricos");

                }
            }
        }

        public string Nit
        {
            get { return nit; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Length == 9)
                    nit = value;
                else
                {
                    Console.WriteLine("El Nit debe tener exactamente 9 caracteres");

                }
            }
        }
         public Dueno() { }
        public Dueno(int idDueno, string nombre, string dpi, string nit)
        {
            IdDueno = idDueno;
            Nombre = nombre;
            Dpi = dpi;
            Nit = nit;
        }
    }

}
