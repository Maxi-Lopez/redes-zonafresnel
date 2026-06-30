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

            // ============================================
            // CÁLCULO CORREGIDO - USANDO 60% COMO REFERENCIA
            // ============================================
            double porcentajeObstruido = 0;
            double porcentajeLibre = 0;

            if (radioFresnel60 > 0)  // Usar el 60% como referencia
            {
                if (clearance >= radioFresnel60)
                {
                    // El clearance supera el 60% - zona aceptable
                    porcentajeObstruido = 0;
                }
                else if (clearance <= 0)
                {
                    // El obstáculo está en o por encima de la línea de vista
                    porcentajeObstruido = 100;
                }
                else
                {
                    // Cálculo basado en el 60%: (radio60 - clearance) / radio60 * 100
                    porcentajeObstruido = ((radioFresnel60 - clearance) / radioFresnel60) * 100;
                }
                
                // Limitar y redondear
                porcentajeObstruido = Math.Min(100, Math.Max(0, porcentajeObstruido));
                porcentajeLibre = 100 - porcentajeObstruido;
            }
            else
            {
                porcentajeLibre = 100;
                porcentajeObstruido = 0;
            }

            // Determinar estado
            if (porcentajeObstruido < 0.01)  // Tolerancia por punto flotante
            {
                resultado.Estado = "✅ ENLACE LIBRE (60%)";
                resultado.Color = "#07ff07";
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

            // ============================================
            // RECOMENDACIONES MEJORADAS
            // ============================================
            string recomendacion = "";
            if (porcentajeObstruido < 0.01)
            {
                recomendacion = "🌟 Excelente! La zona de Fresnel al 60% está completamente despejada.";
            }
            else if (porcentajeObstruido < 20)
            {
                recomendacion = "✅ Muy buena. El clearance supera el 60% de Fresnel con holgura.";
            }
            else if (porcentajeObstruido < 40)
            {
                recomendacion = "✅ Aceptable. El enlace cumple con el criterio del 60%.";
            }
            else if (porcentajeObstruido < 60)
            {
                recomendacion = "⚠️ Regular. El clearance está por debajo del 60%.\n• Aumentar altura de antenas\n• Reducir obstáculo\n• Relocalizar";
            }
            else if (porcentajeObstruido < 80)
            {
                recomendacion = "❌ Mala. No recomendado para enlaces críticos.\n• Aumentar altura significativamente\n• Usar repetidor\n• Buscar trayectoria alternativa";
            }
            else
            {
                recomendacion = "🚫 Muy mala. Enlace inviable.\n• Reubicar completamente\n• Usar repetidor activo\n• Considerar enlace alternativo";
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