using System;
using System.Collections.Generic;

namespace zonaFresnelC.Models
{
    // Datos de entrada
    public class DatosEntrada
    {
        public double AlturaA { get; set; }          // metros
        public double AlturaB { get; set; }          // metros
        public double DistanciaTotal { get; set; }   // kilómetros
        public double DistanciaObstaculo { get; set; } // kilómetros
        public double AlturaObstaculo { get; set; }  // metros
        public double Frecuencia { get; set; }       // MHz
        public bool Mostrar60 { get; set; }          // Mostrar zona al 60%
    }

    // Resultados del análisis
    public class ResultadoAnalisis
    {
        public string Estado { get; set; } = "";
        public string Color { get; set; } = "Gray";
        public double PorcentajeLibre { get; set; }
        public double PorcentajeObstruido { get; set; }
        public double RadioFresnel_m { get; set; }
        public double RadioFresnel_60_m { get; set; }
        public double AlturaLineaVista_m { get; set; }
        public double Clearance_m { get; set; }
        public string Recomendacion { get; set; } = "";
    }

    // Punto para la gráfica
    public class PuntoFresnel
    {
        public double Distancia { get; set; }      // km
        public double Radio100 { get; set; }       // m
        public double Radio60 { get; set; }        // m
        public double LineaVista { get; set; }     // m
    }
}