using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ReproductorMusical.Audio;
using ReproductorMusical.Efectos;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Interfaz
{
    /// <summary>
    /// Ventana principal: controles del reproductor, selector de efecto, colores (predefinidos o
    /// personalizado), barra de progreso, FPS y pantalla completa. Cada ~16 ms:
    ///   audio.ObtenerFrame() -> efecto.Actualizar() -> efecto.Dibujar() -> pantalla.
    /// Atajos: Espacio = reproducir/pausar, F11 = pantalla completa, Esc = salir de pantalla completa.
    /// Dueno: Laura (interfaz y personalizacion).
    /// </summary>
    public sealed class VentanaPrincipal : Form
    {
        private const int AnchoLienzo = 960;
        private const int AltoLienzo = 540;

        private readonly IServicioAudio audio = FabricaServicioAudio.Crear();
        private readonly Lienzo lienzo = new Lienzo(AnchoLienzo, AltoLienzo);
        private readonly List<IEfecto> efectos = RegistroEfectos.CrearTodos();
        private readonly Timer temporizador = new Timer { Interval = 16 };
        private readonly Stopwatch reloj = Stopwatch.StartNew();

        private IEfecto efectoActual;
        private Paleta paletaActual = Paleta.Todas[0];
        private double ultimoTiempo;
        private int indicePaletaPersonalizada = -1;

        private int contadorCuadros;
        private double inicioVentanaFps;

        private bool pantallaCompleta;
        private FormBorderStyle bordeAnterior;
        private FormWindowState estadoAnterior;

        private PanelVisualizacion vista;
        private TableLayoutPanel panelInferior;
        private Button btnAbrir, btnReproducir, btnPausar, btnDetener, btnColor;
        private TrackBar barraVolumen;
        private ComboBox cmbEfecto, cmbPaleta;
        private ProgressBar progreso;
        private Label lblTiempo, lblArchivo, lblFps;

        public VentanaPrincipal()
        {
            Text = "Reproductor Musical - Visualizador";
            ClientSize = new Size(1100, 740);
            MinimumSize = new Size(900, 600);
            BackColor = Color.FromArgb(24, 24, 28);
            ForeColor = Color.White;

            ConstruirInterfaz();

            foreach (IEfecto efecto in efectos) cmbEfecto.Items.Add(efecto);
            if (cmbEfecto.Items.Count > 0) cmbEfecto.SelectedIndex = 0;
            foreach (Paleta paleta in Paleta.Todas) cmbPaleta.Items.Add(paleta);
            cmbPaleta.SelectedIndex = 0;

            barraVolumen.Value = (int)(audio.Volumen * 100);
            lblArchivo.Text = audio.EstaCargado ? audio.ArchivoActual : "Abre un archivo MP3 o WAV";

            temporizador.Tick += AlTick;
            temporizador.Start();
        }

        private void ConstruirInterfaz()
        {
            vista = new PanelVisualizacion(lienzo) { Dock = DockStyle.Fill };
            vista.DoubleClick += delegate { AlternarPantallaCompleta(); };

            panelInferior = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 118,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(8, 4, 8, 4)
            };
            panelInferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panelInferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panelInferior.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

            var fila1 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var fila2 = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };

            btnAbrir = CrearBoton("Abrir...", AlClicAbrir);
            btnReproducir = CrearBoton("Reproducir", delegate { AlClicReproducir(); });
            btnPausar = CrearBoton("Pausar", delegate { audio.Pausar(); });
            btnDetener = CrearBoton("Detener", delegate { audio.Detener(); });

            barraVolumen = new TrackBar
            {
                Minimum = 0,
                Maximum = 100,
                TickStyle = TickStyle.None,
                Width = 150,
                Margin = new Padding(4, 6, 4, 0),
                TabStop = false
            };
            barraVolumen.Scroll += delegate { audio.Volumen = barraVolumen.Value / 100f; };

            lblTiempo = CrearEtiqueta("00:00 / 00:00");
            lblFps = CrearEtiqueta("");

            fila1.Controls.AddRange(new Control[] { btnAbrir, btnReproducir, btnPausar, btnDetener, CrearEtiqueta("Volumen"), barraVolumen, lblTiempo, lblFps });

            cmbEfecto = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300, DisplayMember = "Nombre", Margin = new Padding(4, 8, 12, 0) };
            cmbEfecto.SelectedIndexChanged += AlCambiarEfecto;
            cmbPaleta = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150, Margin = new Padding(4, 8, 6, 0) };
            cmbPaleta.SelectedIndexChanged += AlCambiarPaleta;
            btnColor = CrearBoton("Color...", AlClicColorPersonalizado);
            btnColor.Width = 80;
            lblArchivo = CrearEtiqueta("");

            fila2.Controls.AddRange(new Control[] { CrearEtiqueta("Efecto"), cmbEfecto, CrearEtiqueta("Colores"), cmbPaleta, btnColor, lblArchivo });

            progreso = new ProgressBar { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1000, Margin = new Padding(6, 4, 6, 2) };

            panelInferior.Controls.Add(fila1, 0, 0);
            panelInferior.Controls.Add(fila2, 0, 1);
            panelInferior.Controls.Add(progreso, 0, 2);

            Controls.Add(vista);
            Controls.Add(panelInferior);
        }

        private Button CrearBoton(string text, EventHandler onClick)
        {
            var b = new Button
            {
                Text = text,
                Width = 100,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 52, 60),
                ForeColor = Color.White,
                Margin = new Padding(4, 4, 4, 0),
                TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 100);
            b.Click += onClick;
            return b;
        }

        private static Label CrearEtiqueta(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(8, 10, 4, 0),
                ForeColor = Color.Gainsboro
            };
        }

        // ---------------------------------------------------------------- acciones

        private void AlClicAbrir(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Abrir archivo de audio";
                dialog.Filter = "Audio (*.mp3;*.wav)|*.mp3;*.wav|Todos los archivos|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    audio.Cargar(dialog.FileName);
                    lblArchivo.Text = string.IsNullOrEmpty(audio.ArchivoActual) ? Path.GetFileName(dialog.FileName) : audio.ArchivoActual;
                    audio.Reproducir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo abrir el archivo:\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AlClicReproducir()
        {
            if (!audio.EstaCargado)
            {
                MessageBox.Show(this, "Primero abre un archivo MP3 o WAV.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            audio.Reproducir();
        }

        private void AlternarReproduccion()
        {
            if (audio.EstaReproduciendo) audio.Pausar();
            else AlClicReproducir();
        }

        private void AlCambiarEfecto(object sender, EventArgs e)
        {
            efectoActual = cmbEfecto.SelectedItem as IEfecto;
            if (!temporizador.Enabled) temporizador.Start();   // reanuda si un efecto fallo antes
        }

        private void AlCambiarPaleta(object sender, EventArgs e)
        {
            Paleta selected = cmbPaleta.SelectedItem as Paleta;
            if (selected != null) paletaActual = selected;
        }

        private void AlClicColorPersonalizado(object sender, EventArgs e)
        {
            using (var dialog = new ColorDialog { FullOpen = true, Color = Color.FromArgb(paletaActual.Primario) })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                Paleta custom = Paleta.DesdeColor("Personalizado", dialog.Color.ToArgb());
                if (indicePaletaPersonalizada < 0)
                    indicePaletaPersonalizada = cmbPaleta.Items.Add(custom);
                else
                    cmbPaleta.Items[indicePaletaPersonalizada] = custom;
                cmbPaleta.SelectedIndex = indicePaletaPersonalizada;
            }
        }

        private void AlternarPantallaCompleta()
        {
            if (!pantallaCompleta)
            {
                bordeAnterior = FormBorderStyle;
                estadoAnterior = WindowState;
                panelInferior.Visible = false;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Normal;
                WindowState = FormWindowState.Maximized;
                pantallaCompleta = true;
            }
            else
            {
                FormBorderStyle = bordeAnterior;
                WindowState = estadoAnterior;
                panelInferior.Visible = true;
                pantallaCompleta = false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Space:
                    AlternarReproduccion();
                    return true;
                case Keys.F11:
                    AlternarPantallaCompleta();
                    return true;
                case Keys.Escape:
                    if (pantallaCompleta)
                    {
                        AlternarPantallaCompleta();
                        return true;
                    }
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ---------------------------------------------------------------- bucle de animacion

        private void AlTick(object sender, EventArgs e)
        {
            double now = reloj.Elapsed.TotalSeconds;
            double dt = Math.Min(now - ultimoTiempo, 0.1);
            ultimoTiempo = now;

            try
            {
                AudioFrame frame = audio.ObtenerFrame();
                if (efectoActual != null)
                {
                    efectoActual.Actualizar(frame, dt);
                    lienzo.RestablecerRecorte();
                    lienzo.Limpiar(paletaActual.Fondo);
                    efectoActual.Dibujar(lienzo, paletaActual);
                    lienzo.RestablecerRecorte();
                }
            }
            catch (Exception ex)
            {
                temporizador.Stop();
                string name = efectoActual != null ? efectoActual.Nombre : "(ninguno)";
                MessageBox.Show(this, "Error en el efecto '" + name + "':\n\n" + ex, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;   // el cuadro se reanuda al elegir otro efecto
            }

            vista.Invalidate();
            ActualizarEstado(now);
        }

        private void ActualizarEstado(double now)
        {
            TimeSpan position = audio.Posicion;
            TimeSpan duration = audio.Duracion;
            lblTiempo.Text = FormatoTiempo(position) + " / " + FormatoTiempo(duration);
            progreso.Value = duration.TotalSeconds > 0
                ? (int)Math.Max(0, Math.Min(1000, position.TotalSeconds / duration.TotalSeconds * 1000))
                : 0;

            contadorCuadros++;
            if (now - inicioVentanaFps >= 0.5)
            {
                lblFps.Text = "FPS: " + (int)Math.Round(contadorCuadros / (now - inicioVentanaFps));
                contadorCuadros = 0;
                inicioVentanaFps = now;
            }
        }

        private static string FormatoTiempo(TimeSpan t)
        {
            return string.Format("{0:00}:{1:00}", (int)t.TotalMinutes, t.Seconds);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            temporizador.Stop();
            audio.Dispose();
            lienzo.Dispose();
            base.OnFormClosed(e);
        }
    }
}
