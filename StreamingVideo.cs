using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetFeetch
{
    public class StreamingVideo : Descarga
    {
        public int BufferMinimo { get; set; }

        public StreamingVideo(int tamanoMegas, int bufferMinimo)
            : base(tamanoMegas)
        {
            BufferMinimo = bufferMinimo;
        }

        public override string ActualizarProgreso(int megasDescargados)
        {
            int avance = (megasDescargados * 100) / TamanoMegas;

            Progreso += avance;

            if (Progreso < BufferMinimo)
            {
                return $"Progreso: {Progreso}%. Cargando... Video pausado.";
            }

            return $"Progreso: {Progreso}%. Buffer suficiente para reproducir.";
        }
    }
}