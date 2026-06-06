using System;
using System.Collections.Generic;
using System.Text;

namespace sistema.logica1
{
    public class Dueno
    {
        private int idDueno;
        private string nombre = "";
        private string dpi = "";
        private string nit = "";

        public int IdDueno
        {
            get { return idDueno; }
            set { if (value >= 0) idDueno = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length >= 3) nombre = value; }
        }

        public string Dpi
        {
            get { return dpi; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length == 13 && long.TryParse(value, out _)) dpi = value; }
        }

        public string Nit
        {
            get { return nit; }
            set { if (!string.IsNullOrWhiteSpace(value) && value.Length == 9) nit = value; }
        }

        public Dueno(string nombre, string dpi, string nit)
        {
            Nombre = nombre;
            Dpi = dpi;
            Nit = nit;
        }
    }
}
