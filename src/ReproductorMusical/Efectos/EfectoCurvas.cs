using System;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Curvas;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Efectos con curvas parametricas:
    ///   - Anillo de B-Splines cerradas (4 capas anidadas): 16 puntos de control sobre una circunferencia
    ///     cuyo radio sigue las bandas del espectro; gira con los medios. Se ven los puntos de control.
    ///   - Cuatro curvas de Bezier cubicas horizontales (arriba y abajo) que ondulan con graves y agudos.
    /// Dueno: Tammy.
    /// </summary>
    public sealed class EfectoCurvas : IEfecto
    {
        private const int CantidadPuntosControl = 16;

        private readonly float[] bands = new float[AudioFrame.CantidadBandas];
        private float bass, mid, treble;
        private float phase;
        private float wavePhase;

        public string Nombre { get { return "Curvas Bezier y B-Spline"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            float dt = (float)deltaSegundos;
            for (int i = 0; i < bands.Length; i++)
                bands[i] += (frame.Bandas[i] - bands[i]) * (1f - (float)Math.Exp((frame.Bandas[i] > bands[i] ? 28f : 8f) * -dt));

            bass = Seguir(bass, frame.Graves, dt);
            mid = Seguir(mid, frame.Medios, dt);
            treble = Seguir(treble, frame.Agudos, dt);

            phase += dt * (0.25f + mid * 2.0f);
            wavePhase += dt * (1.0f + treble * 4.0f);
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            DibujarOndasBezier(lienzo, paleta);
            DibujarAnilloSpline(lienzo, paleta);
        }

        private void DibujarAnilloSpline(Lienzo lienzo, Paleta paleta)
        {
            float cx = lienzo.Ancho / 2f;
            float cy = lienzo.Alto / 2f;

            // Radio de cada punto de control segun una banda (simetrico: izquierda y derecha iguales).
            var radius = new float[CantidadPuntosControl];
            for (int i = 0; i < CantidadPuntosControl; i++)
            {
                int mirrored = i < CantidadPuntosControl / 2 ? i : CantidadPuntosControl - 1 - i;
                int band = mirrored * 3;                          // graves -> agudos
                radius[i] = 70f + 90f * bands[band] + 35f * bass;
            }

            for (int layer = 0; layer < 4; layer++)
            {
                float scale = 1f - layer * 0.2f;
                var pts = new PointF[CantidadPuntosControl];
                for (int i = 0; i < CantidadPuntosControl; i++)
                {
                    double a = phase * (layer % 2 == 0 ? 1 : -1) + i * 2.0 * Math.PI / CantidadPuntosControl;
                    pts[i] = new PointF(cx + (float)Math.Cos(a) * radius[i] * scale,
                                        cy + (float)Math.Sin(a) * radius[i] * scale);
                }

                var spline = new CurvaBSpline(pts, true);
                int color = paleta.Degradado(layer / 3f);
                spline.Dibujar(lienzo, 12, color);

                if (layer == 0)
                {
                    // Puntos de control de la capa exterior.
                    foreach (PointF p in pts)
                        lienzo.RellenarRectangulo((int)p.X - 3, (int)p.Y - 3, 6, 6, paleta.Acento);
                }
            }
        }

        private void DibujarOndasBezier(Lienzo lienzo, Paleta paleta)
        {
            const int margin = 30;
            float w = lienzo.Ancho;
            float[] baseY = { 70f, 100f, lienzo.Alto - 100f, lienzo.Alto - 70f };

            for (int k = 0; k < baseY.Length; k++)
            {
                bool top = k < 2;
                float dir = top ? 1f : -1f;
                float amp1 = (20f + 85f * bass) * dir;
                float amp2 = (15f + 80f * treble) * -dir;
                float shift = (float)Math.Sin(wavePhase + k * 0.9) * 30f;

                var curve = new CurvaBezier(
                    new PointF(margin, baseY[k]),
                    new PointF(w * 0.33f, baseY[k] + amp1 + shift),
                    new PointF(w * 0.66f, baseY[k] + amp2 - shift),
                    new PointF(w - margin, baseY[k]));

                curve.Dibujar(lienzo, 60, UtilColor.Escalar(paleta.Degradado(0.15f + k * 0.25f), 0.55f + 0.45f * (k % 2)));
            }
        }

        private static float Seguir(float current, float target, float dt)
        {
            float rate = target > current ? 25f : 7f;
            return current + (target - current) * (1f - (float)Math.Exp(-rate * dt));
        }
    }
}
