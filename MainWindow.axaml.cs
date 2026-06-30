using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using zonaFresnelC.Models;
using zonaFresnelC.Services;

namespace zonaFresnelC
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            
            var btnCalcular = this.FindControl<Button>("btnCalcular");
            if (btnCalcular != null)
                btnCalcular.Click += BtnCalcular_Click;
        }

        private async void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                var txtAlturaA = this.FindControl<TextBox>("txtAlturaA");
                var txtAlturaB = this.FindControl<TextBox>("txtAlturaB");
                var txtDistanciaTotal = this.FindControl<TextBox>("txtDistanciaTotal");
                var txtFrecuencia = this.FindControl<TextBox>("txtFrecuencia");
                var txtDistObstaculo = this.FindControl<TextBox>("txtDistObstaculo");
                var txtAltObstaculo = this.FindControl<TextBox>("txtAltObstaculo");
                var chkMostrar60 = this.FindControl<CheckBox>("chkMostrar60");
                
                if (txtAlturaA == null || txtAlturaB == null || txtDistanciaTotal == null ||
                    txtFrecuencia == null || txtDistObstaculo == null || txtAltObstaculo == null ||
                    chkMostrar60 == null)
                {
                    throw new Exception("Error en la inicialización de controles");
                }

                var datos = new DatosEntrada
                {
                    AlturaA = double.Parse(txtAlturaA.Text ?? "0"),
                    AlturaB = double.Parse(txtAlturaB.Text ?? "0"),
                    DistanciaTotal = double.Parse(txtDistanciaTotal.Text ?? "0"),
                    DistanciaObstaculo = double.Parse(txtDistObstaculo.Text ?? "0"),
                    AlturaObstaculo = double.Parse(txtAltObstaculo.Text ?? "0"),
                    Frecuencia = double.Parse(txtFrecuencia.Text ?? "0"),
                    Mostrar60 = chkMostrar60.IsChecked ?? true
                };

                // ============================================
                // VALIDACIONES COMPLETAS
                // ============================================
                if (datos.AlturaA <= 0 || datos.AlturaB <= 0)
                    throw new Exception("Las alturas de las antenas deben ser mayores a cero");
                
                if (datos.DistanciaTotal <= 0)
                    throw new Exception("La distancia total debe ser mayor a cero");
                
                if (datos.Frecuencia <= 0)
                    throw new Exception("La frecuencia debe ser mayor a cero");
                
                if (datos.AlturaObstaculo < 0)
                    throw new Exception("La altura del obstáculo no puede ser negativa");
                
                if (datos.DistanciaObstaculo < 0 || datos.DistanciaObstaculo > datos.DistanciaTotal)
                    throw new Exception($"La distancia del obstáculo debe estar dentro del enlace (0 - {datos.DistanciaTotal} km)");

                // Advertencias (no bloquean)
                if (datos.Frecuencia < 300)
                {
                    // Mostrar advertencia de frecuencia baja
                }
                
                if (datos.DistanciaTotal > 100)
                {
                    // Mostrar advertencia de distancia grande
                }

                // Calcular
                var resultado = Calculos.AnalizarEnlace(datos);
                var puntos = Calculos.CalcularPuntosFresnel(datos);

                // Actualizar UI
                ActualizarResultados(resultado);
                DibujarGrafico(puntos, datos);

                // Actualizar estado
                var lblEstado = this.FindControl<TextBlock>("lblEstado");
                var lblIndicador = this.FindControl<TextBlock>("lblIndicador");
                var progressBar = this.FindControl<ProgressBar>("progressBar");
                var lblLibre = this.FindControl<TextBlock>("lblLibre");
                var lblObstruido = this.FindControl<TextBlock>("lblObstruido");
                var lblRecomendacion = this.FindControl<TextBlock>("lblRecomendacion");
                var lblCalidad = this.FindControl<TextBlock>("lblCalidad");

                if (lblEstado != null)
                {
                    lblEstado.Text = resultado.Estado;
                    lblEstado.Foreground = new SolidColorBrush(ColorFromHex(resultado.Color));
                }
                
                if (lblIndicador != null)
                    lblIndicador.Foreground = new SolidColorBrush(ColorFromHex(resultado.Color));

                if (progressBar != null)
                {
                    progressBar.Value = Math.Min(100, resultado.PorcentajeObstruido);
                    progressBar.Foreground = new SolidColorBrush(
                        resultado.PorcentajeObstruido < 40 ? Colors.Green : Colors.Red
                    );
                }

                if (lblLibre != null)
                    lblLibre.Text = $"✅ Zona libre: {resultado.PorcentajeLibre:F1} %";
                if (lblObstruido != null)
                    lblObstruido.Text = $"❌ Zona obstruida: {resultado.PorcentajeObstruido:F1} %";
                if (lblRecomendacion != null)
                    lblRecomendacion.Text = resultado.Recomendacion;
                if (lblCalidad != null)
                    lblCalidad.Text = ObtenerCalidad(resultado);
            }
            catch (Exception ex)
            {
                var dialog = new Window
                {
                    Title = "Error",
                    Width = 400,
                    Height = 150,
                    Background = new SolidColorBrush(Color.FromRgb(40, 40, 40)),
                    Content = new StackPanel
                    {
                        Margin = new Thickness(20),
                        Children =
                        {
                            new TextBlock 
                            { 
                                Text = $"Error: {ex.Message}", 
                                Foreground = Brushes.White,
                                TextWrapping = TextWrapping.Wrap
                            },
                            new Button
                            {
                                Content = "Aceptar",
                                Margin = new Thickness(0, 20, 0, 0),
                                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                            }
                        }
                    }
                };
                
                var btnAceptar = (Button)((StackPanel)dialog.Content).Children[1];
                btnAceptar.Click += (s, args) => dialog.Close();
                
                await dialog.ShowDialog(this);
            }
        }

        private void ActualizarResultados(ResultadoAnalisis resultado)
        {
            var lblRadio100 = this.FindControl<TextBlock>("lblRadio100");
            var lblRadio60 = this.FindControl<TextBlock>("lblRadio60");
            var lblLineaVista = this.FindControl<TextBlock>("lblLineaVista");
            var lblEspacioLibre = this.FindControl<TextBlock>("lblEspacioLibre");
            var lblClearance = this.FindControl<TextBlock>("lblClearance");

            if (lblRadio100 != null)
                lblRadio100.Text = $"📡 Radio Fresnel (100%): {resultado.RadioFresnel_m:F2} m";
            
            if (lblRadio60 != null)
                lblRadio60.Text = $"🎯 Radio Fresnel (60%): {resultado.RadioFresnel_60_m:F2} m";
            
            if (lblLineaVista != null)
                lblLineaVista.Text = $"📏 Altura línea vista: {resultado.AlturaLineaVista_m:F2} m";
            
            if (lblEspacioLibre != null)
            {
                lblEspacioLibre.Text = $"🔄 Espacio libre: {resultado.Clearance_m:F2} m";
                lblEspacioLibre.Foreground = new SolidColorBrush(
                    resultado.Clearance_m >= 0 ? Colors.Green : Colors.Red
                );
            }

            if (lblClearance != null && resultado.RadioFresnel_60_m > 0)
            {
                double ratio = resultado.Clearance_m / resultado.RadioFresnel_60_m;
                string status = ratio >= 1 ? "✅ Despejado" : 
                               (ratio >= 0.6 ? "⚠️ Aceptable" : "❌ Insuficiente");
                Color color = ratio >= 1 ? Colors.Green : 
                             (ratio >= 0.6 ? Colors.Orange : Colors.Red);
                lblClearance.Text = $"📊 Relación clearance/Fresnel: {ratio:F2} ({status})";
                lblClearance.Foreground = new SolidColorBrush(color);
            }
        }

        private void DibujarGrafico(List<PuntoFresnel> puntos, DatosEntrada datos)
        {
            var canvasGrafico = this.FindControl<Canvas>("canvasGrafico");
            if (canvasGrafico == null || puntos.Count == 0)
                return;

            canvasGrafico.Children.Clear();
            
            double width = canvasGrafico.Bounds.Width;
            double height = canvasGrafico.Bounds.Height;
            
            if (width <= 0 || height <= 0)
            {
                Dispatcher.UIThread.InvokeAsync(() => DibujarGrafico(puntos, datos), DispatcherPriority.Background);
                return;
            }

            // Márgenes para el gráfico
            double marginLeft = 50;
            double marginRight = 30;
            double marginTop = 30;
            double marginBottom = 40;
            
            double plotWidth = width - marginLeft - marginRight;
            double plotHeight = height - marginTop - marginBottom;

            double maxDistancia = datos.DistanciaTotal * 1.1;
            double maxAltura = Math.Max(datos.AlturaA, datos.AlturaB) + 35;
            double minAltura = -5;

            double scaleX = plotWidth / maxDistancia;
            double scaleY = plotHeight / (maxAltura - minAltura);

            // Función para convertir coordenadas
            double ToCanvasX(double x) => marginLeft + x * scaleX;
            double ToCanvasY(double y) => marginTop + plotHeight - (y - minAltura) * scaleY;

            // 1. Dibujar fondo del gráfico
            var fondo = new Avalonia.Controls.Shapes.Rectangle
            {
                Fill = new SolidColorBrush(Color.FromRgb(35, 35, 35)),
                Width = plotWidth,
                Height = plotHeight
            };
            Canvas.SetLeft(fondo, marginLeft);
            Canvas.SetTop(fondo, marginTop);
            canvasGrafico.Children.Add(fondo);

            // 2. Dibujar grid
            for (double d = 0; d <= datos.DistanciaTotal; d += datos.DistanciaTotal / 10)
            {
                double x = ToCanvasX(d);
                var line = new Avalonia.Controls.Shapes.Line
                {
                    StartPoint = new Point(x, marginTop),
                    EndPoint = new Point(x, marginTop + plotHeight),
                    Stroke = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                    StrokeThickness = 0.5
                };
                canvasGrafico.Children.Add(line);
            }

            for (double h = 0; h <= maxAltura; h += maxAltura / 10)
            {
                double y = ToCanvasY(h);
                if (y >= marginTop && y <= marginTop + plotHeight)
                {
                    var line = new Avalonia.Controls.Shapes.Line
                    {
                        StartPoint = new Point(marginLeft, y),
                        EndPoint = new Point(marginLeft + plotWidth, y),
                        Stroke = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                        StrokeThickness = 0.5
                    };
                    canvasGrafico.Children.Add(line);
                }
            }

            // 3. Colecciones de puntos
            var puntosSuperior100 = new List<Point>();
            var puntosInferior100 = new List<Point>();
            var puntosSuperior60 = new List<Point>();
            var puntosInferior60 = new List<Point>();
            var puntosLineaVista = new List<Point>();

            foreach (var p in puntos)
            {
                double x = ToCanvasX(p.Distancia);
                double yLinea = ToCanvasY(p.LineaVista);
                
                puntosLineaVista.Add(new Point(x, yLinea));
                
                if (p.Radio100 > 0)
                {
                    double ySup100 = ToCanvasY(p.LineaVista + p.Radio100);
                    double yInf100 = ToCanvasY(p.LineaVista - p.Radio100);
                    puntosSuperior100.Add(new Point(x, ySup100));
                    puntosInferior100.Add(new Point(x, yInf100));
                }

                if (datos.Mostrar60 && p.Radio60 > 0)
                {
                    double ySup60 = ToCanvasY(p.LineaVista + p.Radio60);
                    double yInf60 = ToCanvasY(p.LineaVista - p.Radio60);
                    puntosSuperior60.Add(new Point(x, ySup60));
                    puntosInferior60.Add(new Point(x, yInf60));
                }
            }

            // 4. Zona Fresnel 100%
            if (puntosSuperior100.Count > 0)
            {
                var polygon100 = new Avalonia.Controls.Shapes.Polygon
                {
                    Fill = new SolidColorBrush(Color.FromArgb(40, 0, 255, 0)),
                    Stroke = new SolidColorBrush(Color.FromArgb(100, 0, 255, 0)),
                    StrokeThickness = 1
                };
                
                foreach (var p in puntosSuperior100)
                    polygon100.Points.Add(p);
                for (int i = puntosInferior100.Count - 1; i >= 0; i--)
                    polygon100.Points.Add(puntosInferior100[i]);
                
                canvasGrafico.Children.Add(polygon100);
            }

            // 5. Zona Fresnel 60%
            if (datos.Mostrar60 && puntosSuperior60.Count > 0)
            {
                var polygon60 = new Avalonia.Controls.Shapes.Polygon
                {
                    Fill = new SolidColorBrush(Color.FromArgb(80, 0, 255, 0)),
                    Stroke = new SolidColorBrush(Color.FromArgb(200, 0, 255, 0)),
                    StrokeThickness = 1.5
                };
                
                foreach (var p in puntosSuperior60)
                    polygon60.Points.Add(p);
                for (int i = puntosInferior60.Count - 1; i >= 0; i--)
                    polygon60.Points.Add(puntosInferior60[i]);
                
                canvasGrafico.Children.Add(polygon60);
            }

            // 6. Línea de vista
            if (puntosLineaVista.Count > 0)
            {
                var polyline = new Avalonia.Controls.Shapes.Polyline
                {
                    Stroke = new SolidColorBrush(Color.FromRgb(0, 200, 255)),
                    StrokeThickness = 2.5,
                    StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 8, 4 }
                };
                
                foreach (var p in puntosLineaVista)
                    polyline.Points.Add(p);
                
                canvasGrafico.Children.Add(polyline);
            }

            // 7. Terreno
            var terrenoPuntos = new List<Point>();
            for (double d = 0; d <= datos.DistanciaTotal; d += datos.DistanciaTotal / 100)
            {
                double x = ToCanvasX(d);
                double y = ToCanvasY(0);
                terrenoPuntos.Add(new Point(x, y));
            }
            
            if (terrenoPuntos.Count > 0)
            {
                var terreno = new Avalonia.Controls.Shapes.Polygon
                {
                    Fill = new SolidColorBrush(Color.FromArgb(150, 101, 67, 33))
                };
                
                foreach (var p in terrenoPuntos)
                    terreno.Points.Add(p);
                terreno.Points.Add(new Point(ToCanvasX(datos.DistanciaTotal), ToCanvasY(-5)));
                terreno.Points.Add(new Point(ToCanvasX(0), ToCanvasY(-5)));
                
                canvasGrafico.Children.Add(terreno);
            }

            // 8. Obstáculo con estilo
            if (datos.AlturaObstaculo > 0)
            {
                double xObs = ToCanvasX(datos.DistanciaObstaculo);
                double yObs = ToCanvasY(datos.AlturaObstaculo);
                double xObsIzq = ToCanvasX(datos.DistanciaObstaculo - 0.05);
                double xObsDer = ToCanvasX(datos.DistanciaObstaculo + 0.05);
                double yBase = ToCanvasY(0);
                
                // Calcular clearance para el color
                int idxObs = (int)(datos.DistanciaObstaculo / datos.DistanciaTotal * 500);
                if (idxObs >= puntos.Count) idxObs = puntos.Count - 1;
                double clearance = puntos[idxObs].LineaVista - datos.AlturaObstaculo;
                
                Color colorObs = clearance >= 0 ? 
                    Color.FromRgb(255, 152, 0) : // Naranja si no bloquea
                    Color.FromRgb(244, 67, 54);  // Rojo si bloquea
                
                // Rectángulo del obstáculo
                var rectObs = new Avalonia.Controls.Shapes.Rectangle
                {
                    Fill = new SolidColorBrush(Color.FromArgb(220, colorObs.R, colorObs.G, colorObs.B)),
                    Stroke = new SolidColorBrush(Colors.White),
                    StrokeThickness = 2,
                    Width = xObsDer - xObsIzq,
                    Height = yBase - yObs
                };
                Canvas.SetLeft(rectObs, xObsIzq);
                Canvas.SetTop(rectObs, yObs);
                canvasGrafico.Children.Add(rectObs);
                
                // Borde superior del obstáculo
                var topLine = new Avalonia.Controls.Shapes.Line
                {
                    StartPoint = new Point(xObsIzq, yObs),
                    EndPoint = new Point(xObsDer, yObs),
                    Stroke = new SolidColorBrush(Colors.White),
                    StrokeThickness = 2,
                    StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 4, 4 }
                };
                canvasGrafico.Children.Add(topLine);
                
                // Etiqueta del obstáculo
                var labelObs = new TextBlock
                {
                    Text = $"⛰️ {datos.AlturaObstaculo:F1}m",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 10,
                    FontWeight = FontWeight.Bold,
                    Background = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)),
                    Padding = new Thickness(4, 2, 4, 2)
                };
                double labelX = xObs - 30;
                double labelY = yObs - 30;
                if (labelY < marginTop) labelY = yObs + 10;
                Canvas.SetLeft(labelObs, labelX);
                Canvas.SetTop(labelObs, labelY);
                canvasGrafico.Children.Add(labelObs);
            }

            // 9. Antenas con estilo
            if (puntosLineaVista.Count > 0)
            {
                // Antena A
                double xA = ToCanvasX(0);
                double yA = ToCanvasY(datos.AlturaA);
                
                // Torre
                var torreA = new Avalonia.Controls.Shapes.Line
                {
                    StartPoint = new Point(xA, ToCanvasY(0)),
                    EndPoint = new Point(xA, yA),
                    Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                    StrokeThickness = 3
                };
                canvasGrafico.Children.Add(torreA);
                
                // Antena A (círculo con torre)
                var antenaA = new Avalonia.Controls.Shapes.Ellipse
                {
                    Width = 20,
                    Height = 20,
                    Fill = new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                    Stroke = new SolidColorBrush(Colors.White),
                    StrokeThickness = 2.5
                };
                Canvas.SetLeft(antenaA, xA - 10);
                Canvas.SetTop(antenaA, yA - 10);
                canvasGrafico.Children.Add(antenaA);
                
                // Efecto de brillo en antena A
                var brilloA = new Avalonia.Controls.Shapes.Ellipse
                {
                    Width = 28,
                    Height = 28,
                    Fill = new SolidColorBrush(Color.FromArgb(60, 76, 175, 80)),
                    Stroke = null
                };
                Canvas.SetLeft(brilloA, xA - 14);
                Canvas.SetTop(brilloA, yA - 14);
                canvasGrafico.Children.Add(brilloA);
                
                // Etiqueta Antena A
                var labelA = new TextBlock
                {
                    Text = $"📡 A\n{datos.AlturaA:F1}m",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 9,
                    FontWeight = FontWeight.Bold,
                    TextAlignment = TextAlignment.Center,
                    Background = new SolidColorBrush(Color.FromArgb(180, 0, 0, 0)),
                    Padding = new Thickness(4, 2, 4, 2)
                };
                Canvas.SetLeft(labelA, xA - 25);
                Canvas.SetTop(labelA, yA - 55);
                canvasGrafico.Children.Add(labelA);

                // Antena B
                double xB = ToCanvasX(datos.DistanciaTotal);
                double yB = ToCanvasY(datos.AlturaB);
                
                // Torre
                var torreB = new Avalonia.Controls.Shapes.Line
                {
                    StartPoint = new Point(xB, ToCanvasY(0)),
                    EndPoint = new Point(xB, yB),
                    Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                    StrokeThickness = 3
                };
                canvasGrafico.Children.Add(torreB);
                
                // Antena B
                var antenaB = new Avalonia.Controls.Shapes.Ellipse
                {
                    Width = 20,
                    Height = 20,
                    Fill = new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                    Stroke = new SolidColorBrush(Colors.White),
                    StrokeThickness = 2.5
                };
                Canvas.SetLeft(antenaB, xB - 10);
                Canvas.SetTop(antenaB, yB - 10);
                canvasGrafico.Children.Add(antenaB);
                
                // Efecto de brillo en antena B
                var brilloB = new Avalonia.Controls.Shapes.Ellipse
                {
                    Width = 28,
                    Height = 28,
                    Fill = new SolidColorBrush(Color.FromArgb(60, 76, 175, 80)),
                    Stroke = null
                };
                Canvas.SetLeft(brilloB, xB - 14);
                Canvas.SetTop(brilloB, yB - 14);
                canvasGrafico.Children.Add(brilloB);
                
                // Etiqueta Antena B
                var labelB = new TextBlock
                {
                    Text = $"📡 B\n{datos.AlturaB:F1}m",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 9,
                    FontWeight = FontWeight.Bold,
                    TextAlignment = TextAlignment.Center,
                    Background = new SolidColorBrush(Color.FromArgb(180, 0, 0, 0)),
                    Padding = new Thickness(4, 2, 4, 2)
                };
                double labelBX = xB - 25;
                if (labelBX + 50 > width) labelBX = xB - 50;
                Canvas.SetLeft(labelB, labelBX);
                Canvas.SetTop(labelB, yB - 55);
                canvasGrafico.Children.Add(labelB);
            }

            // 10. Ejes y etiquetas
            // Eje X
            var ejeX = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Point(marginLeft, marginTop + plotHeight),
                EndPoint = new Point(marginLeft + plotWidth, marginTop + plotHeight),
                Stroke = new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)),
                StrokeThickness = 1.5
            };
            canvasGrafico.Children.Add(ejeX);

            // Eje Y
            var ejeY = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Point(marginLeft, marginTop),
                EndPoint = new Point(marginLeft, marginTop + plotHeight),
                Stroke = new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)),
                StrokeThickness = 1.5
            };
            canvasGrafico.Children.Add(ejeY);

            // Etiquetas del eje X
            for (double d = 0; d <= datos.DistanciaTotal; d += datos.DistanciaTotal / 8)
            {
                double x = ToCanvasX(d);
                if (x >= marginLeft && x <= marginLeft + plotWidth)
                {
                    var label = new TextBlock
                    {
                        Text = $"{d:F1}",
                        Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                        FontSize = 9
                    };
                    Canvas.SetLeft(label, x - 12);
                    Canvas.SetTop(label, marginTop + plotHeight + 5);
                    canvasGrafico.Children.Add(label);
                }
            }

            // Etiquetas del eje Y
            for (double h = 0; h <= maxAltura; h += maxAltura / 8)
            {
                double y = ToCanvasY(h);
                if (y >= marginTop && y <= marginTop + plotHeight)
                {
                    var label = new TextBlock
                    {
                        Text = $"{h:F0}",
                        Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                        FontSize = 9
                    };
                    Canvas.SetLeft(label, 5);
                    Canvas.SetTop(label, y - 8);
                    canvasGrafico.Children.Add(label);
                }
            }

            // Títulos de ejes
            var tituloX = new TextBlock
            {
                Text = "Distancia (km)",
                Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                FontSize = 11,
                FontWeight = FontWeight.Bold
            };
            Canvas.SetLeft(tituloX, marginLeft + plotWidth / 2 - 40);
            Canvas.SetTop(tituloX, marginTop + plotHeight + 20);
            canvasGrafico.Children.Add(tituloX);

            var tituloY = new TextBlock
            {
                Text = "Altura (m)",
                Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                FontSize = 11,
                FontWeight = FontWeight.Bold
            };
            Canvas.SetLeft(tituloY, 10);
            Canvas.SetTop(tituloY, marginTop + 5);
            canvasGrafico.Children.Add(tituloY);

            // 11. Leyenda
            double legendX = marginLeft + plotWidth - 160;
            double legendY = marginTop + 10;
            
            var legendBg = new Avalonia.Controls.Shapes.Rectangle
            {
                Fill = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)),
                Width = 150,
                Height = datos.Mostrar60 ? 120 : 90,
                RadiusX = 5,
                RadiusY = 5
            };
            Canvas.SetLeft(legendBg, legendX);
            Canvas.SetTop(legendBg, legendY);
            canvasGrafico.Children.Add(legendBg);
            
            int legendItemY = 10;
            var legendItems = new List<(string text, Color color, bool isLine)>
            {
                ("Zona Fresnel 100%", Color.FromArgb(100, 0, 255, 0), false),
                ("Zona Fresnel 60%", Color.FromArgb(180, 0, 255, 0), false),
                ("Línea de Vista", Color.FromRgb(0, 200, 255), true)
            };
            
            if (datos.AlturaObstaculo > 0)
            {
                int idxObs = (int)(datos.DistanciaObstaculo / datos.DistanciaTotal * 500);
                if (idxObs >= puntos.Count) idxObs = puntos.Count - 1;
                double clearance = puntos[idxObs].LineaVista - datos.AlturaObstaculo;
                Color colorObs = clearance >= 0 ? 
                    Color.FromRgb(255, 152, 0) : 
                    Color.FromRgb(244, 67, 54);
                legendItems.Add(("Obstáculo", colorObs, false));
            }
            
            foreach (var item in legendItems)
            {
                if (!datos.Mostrar60 && item.text == "Zona Fresnel 60%") continue;
                
                if (item.isLine)
                {
                    var line = new Avalonia.Controls.Shapes.Line
                    {
                        StartPoint = new Point(legendX + 10, legendY + legendItemY + 5),
                        EndPoint = new Point(legendX + 30, legendY + legendItemY + 5),
                        Stroke = new SolidColorBrush(item.color),
                        StrokeThickness = 2.5,
                        StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 4, 4 }
                    };
                    canvasGrafico.Children.Add(line);
                }
                else
                {
                    var rect = new Avalonia.Controls.Shapes.Rectangle
                    {
                        Fill = new SolidColorBrush(item.color),
                        Width = 20,
                        Height = 12,
                        RadiusX = 2,
                        RadiusY = 2
                    };
                    Canvas.SetLeft(rect, legendX + 10);
                    Canvas.SetTop(rect, legendY + legendItemY);
                    canvasGrafico.Children.Add(rect);
                }
                
                var label = new TextBlock
                {
                    Text = item.text,
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 9
                };
                Canvas.SetLeft(label, legendX + 40);
                Canvas.SetTop(label, legendY + legendItemY - 2);
                canvasGrafico.Children.Add(label);
                
                legendItemY += 22;
            }
        }

        private string ObtenerCalidad(ResultadoAnalisis resultado)
        {
            if (resultado.PorcentajeObstruido < 0.01)
                return "🌟 EXCELENTE - Enlace óptimo";
            if (resultado.PorcentajeObstruido < 20)
                return "✅ MUY BUENA - Pérdidas mínimas";
            if (resultado.PorcentajeObstruido <= 40)
                return "✅ BUENA - Funciona correctamente";
            if (resultado.PorcentajeObstruido <= 60)
                return "⚠️ REGULAR - Requiere mejora";
            if (resultado.PorcentajeObstruido <= 80)
                return "❌ MALA - No recomendado";
            return "🚫 NULA - Enlace inviable";
        }

        private Color ColorFromHex(string hex)
        {
            if (string.IsNullOrEmpty(hex))
                return Colors.Gray;
            
            if (hex.StartsWith("#"))
                hex = hex.Substring(1);
            
            try
            {
                int r = Convert.ToInt32(hex.Substring(0, 2), 16);
                int g = Convert.ToInt32(hex.Substring(2, 2), 16);
                int b = Convert.ToInt32(hex.Substring(4, 2), 16);
                return Color.FromRgb((byte)r, (byte)g, (byte)b);
            }
            catch
            {
                return Colors.Gray;
            }
        }
    }
}