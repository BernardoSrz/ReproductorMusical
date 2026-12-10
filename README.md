# Reproductor Musical

Aplicación Windows Forms (.NET Framework 4.8) que reproduce archivos MP3/WAV y genera visualizaciones 2D y 3D sincronizadas con el audio mediante algoritmos gráficos propios y FFT propia.

Computación Gráfica · Proyecto IIP · Tammy Caizapanta, Laura Quiroz, Julio Sánchez, Bernardo Suárez.

## Ejecutar

Abrir `ReproductorMusical.sln` en Visual Studio y pulsar `F5`.

## Uso

- **Abrir / Reproducir / Pausar / Detener**: gestión del archivo MP3 o WAV.
- **Espacio**: reproducir o pausar.
- **Volumen**: ajusta el nivel de salida sin afectar el análisis visual.
- **Efecto**: alterna entre *Forma de onda*, *Barras de espectro*, *Figuras geométricas*, *Curvas Bezier y B-Spline*, *Recorte* y *Wireframe 3D*.
- **Colores / Color...**: selecciona paletas predefinidas o genera una personalizada.
- **F11** o **doble clic**: pantalla completa (`Esc` para salir).

## Estructura

- `src/ReproductorMusical/Audio/` – decodificación (NAudio), FFT radix-2 y análisis de frecuencias (Julio)
- `src/ReproductorMusical/Graphics2D/` – lienzo de píxeles, DDA, Bresenham, punto medio, Flood Fill y transformaciones 2D (Bernardo)
- `src/ReproductorMusical/Curves/` – curvas de Bézier y B-Spline (Tammy)
- `src/ReproductorMusical/Clipping/` – recorte Cohen-Sutherland y Sutherland-Hodgman (Tammy)
- `src/ReproductorMusical/Geometry3D/` – mallas, matrices 4×4 y proyección en perspectiva (Laura)
- `src/ReproductorMusical/Effects/` – efectos visuales 2D y 3D sincronizados con el audio
- `src/ReproductorMusical/UI/` – ventana principal, panel de visualización y paletas de color (Laura)