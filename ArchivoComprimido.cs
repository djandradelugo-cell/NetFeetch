using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetFeetch
{
    public class ArchivoComprimido : Descarga
    {
        public bool EsSeguro { get; set; }

        public ArchivoComprimido(int tamanoMegas, bool esSeguro)
            : base(tamanoMegas)
        {
            EsSeguro = esSeguro;
        }

        public override string ActualizarProgreso(int megasDescargados)
        {
            int avance = (megasDescargados * 100) / TamanoMegas;

            Progreso += avance;

            if (Progreso == 100 && !EsSeguro)
            {
                Progreso = 0;

                return "Descarga abortada por amenaza detectada.";
            }

            return $"Archivo descargado al {Progreso}%.";
        }
    }
}