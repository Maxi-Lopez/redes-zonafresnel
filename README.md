📡 Zona Fresnel - Analizador de Enlaces de Microondas

https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet
https://img.shields.io/badge/Avalonia-11.0.0-9B2B9B?logo=avalonia
https://img.shields.io/badge/License-MIT-green.svg
https://img.shields.io/badge/Linux-Fedora-0A66C2?logo=linux
https://img.shields.io/badge/Windows-10%252B-0078D6?logo=windows

    Aplicación profesional para el análisis de la primera zona de Fresnel en enlaces de microondas punto a punto.

https://screenshot.png
📋 Descripción

Zona Fresnel es una herramienta de ingeniería diseñada para calcular y visualizar la primera zona de Fresnel en enlaces de radiofrecuencia. Permite determinar si un obstáculo afecta la calidad del enlace y proporciona recomendaciones técnicas basadas en estándares ITU-R P.526.
🎯 Características Principales

    ✅ Cálculo preciso de la primera zona de Fresnel

    ✅ Visualización gráfica interactiva con la zona al 60% (estándar recomendado)

    ✅ Análisis de obstáculos con indicación visual de interferencia

    ✅ Métricas detalladas: radio Fresnel, clearance, porcentaje de obstrucción

    ✅ Calidad del enlace con recomendaciones técnicas

    ✅ Interfaz moderna con tema oscuro y diseño profesional

    ✅ Multiplataforma: funciona en Linux, Windows y macOS

📊 Qué Calcula

    Radio Fresnel (100%): Radio teórico de la primera zona

    Radio Fresnel (60%): Radio efectivo recomendado para enlaces confiables

    Clearance: Espacio libre entre la línea de vista y el obstáculo

    Porcentaje de obstrucción: Cuánto de la zona está bloqueada

    Calidad del enlace: Clasificación desde "Excelente" hasta "Nulo"

    Relación clearance/Fresnel: Indicador de confiabilidad del enlace

🛠️ Tecnologías Utilizadas
Tecnología	Versión	Propósito
.NET 8.0	8.0 LTS	Framework principal
Avalonia UI	11.0.0	Interfaz gráfica multiplataforma
C#	12.0	Lenguaje de programación
SkiaSharp	2.88.0	Renderizado gráfico
📁 Estructura del Proyecto
text

zonaFresnelC/
├── 📁 Models/
│   └── Datos.cs              # Modelos de datos (entrada, resultados, puntos)
├── 📁 Services/
│   └── Calculos.cs           # Lógica de cálculos de Fresnel
├── 📄 App.axaml              # Configuración de la aplicación
├── 📄 App.axaml.cs           # Code-behind de App
├── 📄 MainWindow.axaml       # Interfaz gráfica (XAML)
├── 📄 MainWindow.axaml.cs    # Lógica de la ventana principal
├── 📄 Program.cs             # Punto de entrada
├── 📄 zonaFresnelC.csproj    # Archivo de proyecto
└── 📄 README.md              # Este archivo

🗂️ Descripción de Archivos
Archivo	Descripción
Models/Datos.cs	Define las clases DatosEntrada, ResultadoAnalisis y PuntoFresnel
Services/Calculos.cs	Contiene toda la lógica matemática para los cálculos de Fresnel
MainWindow.axaml	Define la interfaz gráfica usando XAML
MainWindow.axaml.cs	Controla la interacción y el dibujo del gráfico
Program.cs	Punto de entrada de la aplicación
🚀 Instalación y Ejecución
📦 Requisitos Previos

    .NET SDK 8.0 o superior

    Visual Studio Code (recomendado) o cualquier IDE

🔧 Instalación en Linux (Fedora/Debian/Ubuntu)
bash

# 1. Instalar .NET SDK 8.0
sudo dnf install dotnet-sdk-8.0  # Fedora
# o
sudo apt install dotnet-sdk-8.0  # Debian/Ubuntu

# 2. Clonar el repositorio
git clone https://github.com/tu-usuario/zona-fresnel.git
cd zona-fresnel/zonaFresnelC

# 3. Restaurar dependencias
dotnet restore

# 4. Compilar el proyecto
dotnet build

# 5. Ejecutar la aplicación
dotnet run

🪟 Instalación en Windows
bash

# 1. Descargar e instalar .NET SDK desde:
# https://dotnet.microsoft.com/download/dotnet/8.0

# 2. Clonar el repositorio
git clone https://github.com/tu-usuario/zona-fresnel.git
cd zona-fresnel\zonaFresnelC

# 3. Restaurar dependencias
dotnet restore

# 4. Compilar el proyecto
dotnet build

# 5. Ejecutar la aplicación
dotnet run

🍎 Instalación en macOS
bash

# 1. Instalar .NET SDK con Homebrew
brew install --cask dotnet-sdk

# 2. Clonar el repositorio
git clone https://github.com/tu-usuario/zona-fresnel.git
cd zona-fresnel/zonaFresnelC

# 3. Restaurar dependencias
dotnet restore

# 4. Compilar el proyecto
dotnet build

# 5. Ejecutar la aplicación
dotnet run

📦 Publicar Ejecutable
Para Windows (desde cualquier plataforma)
bash

dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

Para Linux
bash

dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true

Para macOS
bash

dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true

El ejecutable se encontrará en:
text

bin/Release/net8.0/[plataforma]/publish/

🧮 Fórmulas Utilizadas
Radio de la Primera Zona de Fresnel
text

R = 17.32 × √((d₁ × d₂) / (f × d))

Donde:

    R = Radio en metros

    d₁ = Distancia desde antena A al punto (km)

    d₂ = Distancia desde el punto a antena B (km)

    f = Frecuencia en GHz

    d = Distancia total del enlace (km)

Zona al 60%
text

R₆₀ = R × 0.6

Porcentaje de Obstrucción
text

%Obstrucción = (Obstrucción / (2 × R)) × 100

📊 Interpretación de Resultados
Estado	Porcentaje de Obstrucción	Recomendación
🌟 EXCELENTE	0%	Enlace óptimo
✅ MUY BUENA	< 20%	Pérdidas mínimas
✅ BUENA	20% - 40%	Funciona correctamente
⚠️ REGULAR	40% - 60%	Requiere mejora
❌ MALA	60% - 80%	No recomendado
🚫 NULA	> 80%	Enlace inviable
Relación Clearance/Fresnel (60%)
Valor	Interpretación
≥ 1.0	✅ Despejado - Zona completamente libre
0.6 - 1.0	⚠️ Aceptable - Puede funcionar con pérdidas
< 0.6	❌ Insuficiente - No recomendado
🎯 Casos de Uso

    Ingeniería de Telecomunicaciones: Diseño de enlaces punto a punto

    Radioenlaces: Planificación de enlaces de microondas

    Educación: Enseñanza de conceptos de propagación

    Auditoría de Enlaces: Verificación de enlaces existentes

    Instalación de Antenas: Determinación de alturas necesarias

🤝 Contribuciones

¡Las contribuciones son bienvenidas!

    Fork el proyecto

    Crea una rama para tu feature (git checkout -b feature/AmazingFeature)

    Commit tus cambios (git commit -m 'Add some AmazingFeature')

    Push a la rama (git push origin feature/AmazingFeature)

    Abre un Pull Request

📝 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo LICENSE para más detalles.
👨‍💻 Autor

Maximiliano Lopez

    GitHub: @maxilopez

    LinkedIn: Maximiliano Lopez

🙏 Agradecimientos

    ITU-R P.526: Estándar internacional para cálculos de difracción

    Avalonia UI: Framework que hace posible la interfaz multiplataforma

    .NET Foundation: Por el excelente ecosistema de desarrollo

📚 Referencias

    ITU-R P.526 - Propagation by diffraction

    Fresnel Zone - Wikipedia

    Avalonia UI Documentation

    .NET Documentation

<div align="center"> <sub>Built with ❤️ by Maximiliano Lopez</sub> </div> ```

