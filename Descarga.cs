using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetFeetch
{
    public class Descarga
    {
        private int _progreso;

        public int TamanoMegas { get; set; }

        public int Progreso
        {
            get { return _progreso; }
            set
            {
                if (value < 0)
                {
                    _progreso = 0;
                }
                else if (value > 100)
                {
                    _progreso = 100;
                }
                else
                {
                    _progreso = value;
                }
            }
        }

        public Descarga(int tamanoMegas)
        {
            TamanoMegas = tamanoMegas;
            Progreso = 0;
        }

        public virtual string ActualizarProgreso(int megasDescargados)
        {
            int avance = (megasDescargados * 100) / TamanoMegas;

            Progreso += avance;

            return $"Descarga al {Progreso}% completada.";
        }
    }
}