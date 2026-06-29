using System;
using System.Collections.Generic;
using zonaFresnelC.Models;

namespace zonaFresnelC.Services
{
    public static class Calculos
    {
        /// <summary>
        /// Calcula el radio de la primera zona de Fresnel en un punto específico
        /// </summary>
        /// <param name="d1">Distancia desde antena A al punto (km)</param>
        /// <param name="d2">Distancia desde el punto a antena B (km)</param>
        /// <param name="fGhz">Frecuencia en GHz</param>
        /// <param name="dTotal">Distancia total del enlace (km)</param>
        /// <returns>Radio en metros</returns>
        public static double CalcularRadioFresnel(double d1, double d2, double fGhz, double dTotal)
        {
            if (fGhz <= 0 || dTotal <= 0 || d1 <= 0 || d2 <= 0)
                return 0;

            // Fórmula: R = 17.32 * √( (d1 * d2) / (f * d) )
            return 17.32 * Math.Sqrt((d1 * d2) / (fGhz * dTotal));
        }

        /// <summary>
        /// Calcula todos los puntos para la gráfica de la zona de Fresnel
        /// </summary>
        public static List<PuntoFresnel> CalcularPuntosFresnel(DatosEntrada datos, int numPuntos = 500)
        {
            var puntos = new List<PuntoFresnel>();
            double fGhz = datos.Frecuencia / 1000.0;

            for (int i = 0; i <= numPuntos; i++)
            {
                double distancia = (datos.DistanciaTotal * i) / numPuntos;
                double d1 = distancia;
                double d2 = datos.DistanciaTotal - distancia;

                double radio100 = 0;
                double radio60 = 0;
                double lineaVista = 0;

                if (distancia > 0 && distancia < datos.DistanciaTotal)
                {
                    radio100 = CalcularRadioFresnel(d1, d2, fGhz, datos.DistanciaTotal);
                    radio60 = radio100 * 0.6;
                    lineaVista = datos.AlturaA + (datos.AlturaB - datos.AlturaA) * (distancia / datos.DistanciaTotal);
                }
                else if (distancia == 0)
                {
                    lineaVista = datos.AlturaA;
                }
                else if (distancia == datos.DistanciaTotal)
                {
                    lineaVista = datos.AlturaB;
                }

                puntos.Add(new PuntoFresnel
                {
                    Distancia = distancia,
                    Radio100 = radio100,
                    Radio60 = radio60,
                    LineaVista = lineaVista
                });
            }

            return puntos;
        }

        /// <summary>
        /// Analiza el enlace completo y devuelve los resultados
        /// </summary>
        public static ResultadoAnalisis AnalizarEnlace(DatosEntrada datos)
        {
            var resultado = new ResultadoAnalisis();

            double fGhz = datos.Frecuencia / 1000.0;
            
            // Radio de Fresnel en la posición del obstáculo
            double radioFresnel = CalcularRadioFresnel(
                datos.DistanciaObstaculo,
                datos.DistanciaTotal - datos.DistanciaObstaculo,
                fGhz,
                datos.DistanciaTotal
            );

            double radioFresnel60 = radioFresnel * 0.6;

            // Altura de la línea de vista en el obstáculo
            double alturaLineaVista = datos.AlturaA + 
                (datos.AlturaB - datos.AlturaA) * (datos.DistanciaObstaculo / datos.DistanciaTotal);

            // Clearance (espacio libre)
            double clearance = alturaLineaVista - datos.AlturaObstaculo;

            // Calcular porcentaje de obstrucción
            double porcentajeObstruido = 0;
            double porcentajeLibre = 0;

            if (radioFresnel > 0)
            {
                if (clearance >= 0)
                {
                    // El obstáculo está debajo de la línea de vista
                    double obstruccion = Math.Max(0, radioFresnel - clearance);
                    porcentajeObstruido = (obstruccion / (2 * radioFresnel)) * 100;
                }
                else
                {
                    // El obstáculo está por encima de la línea de vista
                    porcentajeObstruido = 100;
                }

                porcentajeObstruido = Math.Min(100, Math.Max(0, porcentajeObstruido));
                porcentajeLibre = 100 - porcentajeObstruido;
            }
            else
            {
                porcentajeLibre = 100;
                porcentajeObstruido = 0;
            }

            // Determinar estado
            if (porcentajeObstruido == 0)
            {
                resultado.Estado = "✅ ENLACE LIBRE";
                resultado.Color = "Green";
            }
            else if (porcentajeObstruido < 40)
            {
                resultado.Estado = "⚠️ PARCIALMENTE OBSTRUIDO";
                resultado.Color = "#FFC107";
            }
            else
            {
                resultado.Estado = "❌ FUERTEMENTE OBSTRUIDO";
                resultado.Color = "#F44336";
            }

            // Generar recomendación
            string recomendacion = "";
            if (porcentajeObstruido == 0)
            {
                recomendacion = "🌟 Excelente! La zona de Fresnel está completamente despejada.";
            }
            else if (porcentajeObstruido < 20)
            {
                recomendacion = "✅ Muy buena. Pérdidas mínimas por obstrucción.";
            }
            else if (porcentajeObstruido < 40)
            {
                recomendacion = "✅ Aceptable. El enlace debería funcionar correctamente.";
            }
            else if (porcentajeObstruido < 60)
            {
                recomendacion = "⚠️ Regular. Considere aumentar la altura de las antenas.";
            }
            else if (porcentajeObstruido < 80)
            {
                recomendacion = "❌ Mala. No recomendado para enlaces críticos.";
            }
            else
            {
                recomendacion = "🚫 Muy mala. El enlace no es viable. Aumente altura de antenas o use frecuencia más alta.";
            }

            // Asignar resultados
            resultado.PorcentajeLibre = porcentajeLibre;
            resultado.PorcentajeObstruido = porcentajeObstruido;
            resultado.RadioFresnel_m = radioFresnel;
            resultado.RadioFresnel_60_m = radioFresnel60;
            resultado.AlturaLineaVista_m = alturaLineaVista;
            resultado.Clearance_m = clearance;
            resultado.Recomendacion = recomendacion;

            return resultado;
        }
    }
}