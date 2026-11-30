using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Expediente_cifrado.Fases;
using Expediente_cifrado.TDA;

namespace Expediente_cifrado
{
    public class FormPrincipal : Form
    {
        // ===== Paleta estilo GTA VI =====
        private static readonly Color Fondo = Color.FromArgb(11, 7, 16);          // casi negro violeta
        private static readonly Color Superficie = Color.FromArgb(22, 14, 30);    // paneles
        private static readonly Color Rosa = Color.FromArgb(255, 79, 163);        // rosa neon
        private static readonly Color Morado = Color.FromArgb(142, 63, 208);
        private static readonly Color Bronce = Color.FromArgb(214, 126, 76);      // subtitulos
        private static readonly Color Gris = Color.FromArgb(150, 150, 160);
        private static readonly Color Texto = Color.FromArgb(240, 236, 245);
        private static readonly Color Turquesa = Color.FromArgb(46, 230, 214);
        private static readonly Color Naranja = Color.FromArgb(255, 140, 66);

        // ===== Estado del pipeline =====
        private string contenido = "";
        private ColaconBicola<Registro>? canal1, canal2, canal3;
        private ColaconBicola<Registro>? colaGuardado, colaEliminados;
        private Bicola<Pagina>? bicolaPaginas;
        private string audioBase64 = "";
        private Carousel? carousel;

        // ===== Controles =====
        private readonly Panel pnlPrincipal = new Panel();
        private readonly BotonNeon[] btnFase = new BotonNeon[6];
        private readonly TableLayoutPanel tblVista = new TableLayoutPanel();
        private readonly Label[] lblT = new Label[3];
        private readonly ListBox[] lst = new ListBox[3];
        private readonly Label lblEstado = new Label();
        private readonly Panel pnlCarrusel = new Panel();
        private readonly PictureBox picImagen = new PictureBox();
        private readonly Label lblDescripcion = new Label();
        private readonly Label lblPagina = new Label();
        private readonly BotonNeon btnAnterior = new BotonNeon();
        private readonly BotonNeon btnSiguiente = new BotonNeon();
        private readonly BotonNeon btnSilencio = new BotonNeon();
        private readonly BarraVolumen barraVolumen = new BarraVolumen();

        public FormPrincipal()
        {
            Text = "ARCHIVOS LEÓNIDA";
            ClientSize = new Size(1150, 720);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Fondo;
            ForeColor = Texto;
            KeyPreview = true;

            ConstruirPrincipal();
            Controls.Add(pnlPrincipal);

            // El audio se detiene siempre al cerrar el formulario
            FormClosing += (s, e) => AudioPlayer.Detener();
        }

        // ================== PANTALLA PRINCIPAL ==================
        private void ConstruirPrincipal()
        {
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.BackColor = Fondo;

            // --- menu de fases (un boton por fase) ---
            FlowLayoutPanel menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 250,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10),
                BackColor = Superficie
            };
            string[] textos =
            {
                "Fase 1: File Reader",
                "Fase 2: Channel Enqueuer",
                "Fase 3: Round Robin Simulator",
                "Fase 4: Destroyer",
                "Fase 5: Story Builder",
                "Fase 6: Carousel"
            };
            for (int i = 0; i < 6; i++)
            {
                BotonNeon b = new BotonNeon
                {
                    Text = textos[i],
                    Width = 228,
                    Height = 54,
                    Enabled = i == 0,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(0, 0, 0, 10)
                };
                btnFase[i] = b;
                menu.Controls.Add(b);
            }
            btnFase[0].Click += Fase1_Click;
            btnFase[1].Click += Fase2_Click;
            btnFase[2].Click += Fase3_Click;
            btnFase[3].Click += Fase4_Click;
            btnFase[4].Click += Fase5_Click;
            btnFase[5].Click += Fase6_Click;

            // --- vista de colas (3 columnas) ---
            tblVista.Dock = DockStyle.Fill;
            tblVista.BackColor = Fondo;
            tblVista.Padding = new Padding(10);
            tblVista.ColumnCount = 3;
            tblVista.RowCount = 2;
            for (int i = 0; i < 3; i++)
                tblVista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblVista.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            tblVista.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            for (int i = 0; i < 3; i++)
            {
                lblT[i] = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = Bronce,
                    BackColor = Fondo,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };
                lst[i] = new ListBox
                {
                    Dock = DockStyle.Fill,
                    HorizontalScrollbar = true,
                    BorderStyle = BorderStyle.None,
                    BackColor = Superficie,
                    ForeColor = Texto,
                    DrawMode = DrawMode.OwnerDrawFixed,
                    ItemHeight = 20,
                    Font = new Font("Consolas", 9F)
                };
                lst[i].DrawItem += DibujarItem;
                tblVista.Controls.Add(lblT[i], i, 0);
                tblVista.Controls.Add(lst[i], i, 1);
            }
            Preparar("Bienvenido");
            lst[0].Items.Add("Pulsa 'Fase 1' para cargar transmisiones.txt.");

            // --- carrusel (Fase 6) ---
            ConstruirCarrusel();

            lblEstado.Dock = DockStyle.Bottom;
            lblEstado.Height = 30;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Padding = new Padding(6, 0, 0, 0);
            lblEstado.BackColor = Superficie;
            lblEstado.ForeColor = Gris;

            Panel contenidoPanel = new Panel { Dock = DockStyle.Fill, BackColor = Fondo };
            contenidoPanel.Controls.Add(tblVista);
            contenidoPanel.Controls.Add(pnlCarrusel);
            contenidoPanel.Controls.Add(lblEstado);

            // franja de acento rosa -> morado en la parte superior
            Panel acento = new Panel { Dock = DockStyle.Top, Height = 4 };
            acento.Paint += (s, e) =>
            {
                Rectangle rc = acento.ClientRectangle;
                if (rc.Width < 2 || rc.Height < 1) return;
                using (LinearGradientBrush br = new LinearGradientBrush(rc, Rosa, Morado, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, rc);
            };
            acento.Resize += (s, e) => acento.Invalidate();

            pnlPrincipal.Controls.Add(contenidoPanel);
            pnlPrincipal.Controls.Add(menu);
            pnlPrincipal.Controls.Add(acento);
        }

        private void ConstruirCarrusel()
        {
            pnlCarrusel.Dock = DockStyle.Fill;
            pnlCarrusel.BackColor = Fondo;
            pnlCarrusel.Padding = new Padding(12);
            pnlCarrusel.Visible = false;

            picImagen.Dock = DockStyle.Fill;
            picImagen.SizeMode = PictureBoxSizeMode.Zoom;
            picImagen.BackColor = Color.Black;

            lblDescripcion.Dock = DockStyle.Bottom;
            lblDescripcion.AutoSize = false;
            lblDescripcion.Height = 140;
            lblDescripcion.BackColor = Superficie;
            lblDescripcion.ForeColor = Texto;
            lblDescripcion.Font = new Font("Segoe UI", 12F);
            lblDescripcion.Padding = new Padding(12, 6, 12, 6);
            lblDescripcion.TextAlign = ContentAlignment.MiddleLeft;

            // --- navegacion ---
            Panel pnlNav = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Fondo, Padding = new Padding(0, 10, 0, 0) };
            lblPagina.Dock = DockStyle.Fill;
            lblPagina.TextAlign = ContentAlignment.MiddleCenter;
            lblPagina.ForeColor = Rosa;
            lblPagina.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAnterior.Dock = DockStyle.Left;
            btnAnterior.Width = 150;
            btnAnterior.Text = "< Anterior";
            btnAnterior.TextAlign = ContentAlignment.MiddleCenter;
            btnSiguiente.Dock = DockStyle.Right;
            btnSiguiente.Width = 150;
            btnSiguiente.Text = "Siguiente >";
            btnSiguiente.TextAlign = ContentAlignment.MiddleCenter;
            pnlNav.Controls.Add(lblPagina);
            pnlNav.Controls.Add(btnAnterior);
            pnlNav.Controls.Add(btnSiguiente);

            // --- audio de fondo: silenciar + volumen (franja superior) ---
            Panel pnlAudio = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Fondo, Padding = new Padding(0, 6, 0, 8) };
            Label lblAudio = new Label
            {
                Text = "Audio de fondo",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Bronce,
                BackColor = Fondo,
                Padding = new Padding(0, 0, 10, 0)
            };
            btnSilencio.Dock = DockStyle.Right;
            btnSilencio.Width = 110;
            btnSilencio.Text = "Silenciar";
            btnSilencio.TextAlign = ContentAlignment.MiddleCenter;

            barraVolumen.Dock = DockStyle.Right;
            barraVolumen.Width = 270;
            barraVolumen.Minimum = 0;
            barraVolumen.Maximum = 100;
            barraVolumen.Value = 100;
            barraVolumen.TabStop = false;
            pnlAudio.Controls.Add(lblAudio);
            pnlAudio.Controls.Add(btnSilencio);
            pnlAudio.Controls.Add(barraVolumen);

            btnSilencio.Click += (s, e) =>
            {
                bool mute = AudioPlayer.Alternarsilencio();
                btnSilencio.Text = mute ? "Activar" : "Silenciar";
                btnSilencio.Resaltado = mute;      // naranja cuando esta silenciado
                barraVolumen.Silenciada = mute;    // la barra se apaga
            };
            barraVolumen.Scroll += (s, e) => AudioPlayer.Fijarvolumen(barraVolumen.Value);

            btnAnterior.Click += (s, e) => { if (carousel != null) Mostrar(carousel.Ant()); };
            btnSiguiente.Click += (s, e) => { if (carousel != null) Mostrar(carousel.Sig()); };

            pnlCarrusel.Controls.Add(picImagen);
            pnlCarrusel.Controls.Add(lblDescripcion);
            pnlCarrusel.Controls.Add(pnlNav);
            pnlCarrusel.Controls.Add(pnlAudio);
        }

        // Flechas del teclado (las captura aunque un boton tenga el foco)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pnlCarrusel.Visible && carousel != null)
            {
                if (keyData == Keys.Left) { Mostrar(carousel.Ant()); return true; }
                if (keyData == Keys.Right) { Mostrar(carousel.Sig()); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ================== COLOR DE LAS LISTAS ==================
        // Cada linea se pinta segun la operacion del registro
        private static Color ColorDe(string texto)
        {
            if (texto.Contains("<IMAGEN>")) return Rosa;
            if (texto.Contains("<AUDIO>")) return Turquesa;
            if (texto.Contains("<DESTRUIR>") || texto.Contains("| DESTRUIR |")) return Naranja;
            if (texto.Contains("<INVERTIR>")) return Color.FromArgb(190, 130, 255);
            return Texto;
        }

        private void DibujarItem(object? sender, DrawItemEventArgs e)
        {
            ListBox? l = sender as ListBox;
            if (l == null || e.Index < 0) return;
            string texto = l.Items[e.Index].ToString() ?? "";
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;

            using (SolidBrush fondo = new SolidBrush(seleccionado ? Color.FromArgb(90, 40, 120) : l.BackColor))
                e.Graphics.FillRectangle(fondo, e.Bounds);

            TextRenderer.DrawText(e.Graphics, texto, l.Font,
                new Point(e.Bounds.X + 4, e.Bounds.Y + 2), ColorDe(texto),
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        // Ajusta el scroll horizontal al texto mas largo de cada lista
        private void AjustarExtents()
        {
            foreach (ListBox l in lst)
            {
                int max = 0;
                foreach (object item in l.Items)
                {
                    int w = TextRenderer.MeasureText(item.ToString() ?? "", l.Font).Width;
                    if (w > max) max = w;
                }
                l.HorizontalExtent = max + 24;
            }
        }

        // ================== HELPERS DE VISTA ==================
        // Muestra n columnas (1 a 3) con sus titulos; la ultima ocupa el espacio restante
        private void Preparar(params string[] titulos)
        {
            int n = titulos.Length;
            for (int i = 0; i < 3; i++)
            {
                bool visible = i < n;
                lblT[i].Visible = visible;
                lst[i].Visible = visible;
                lst[i].Items.Clear();
                tblVista.SetColumnSpan(lblT[i], 1);
                tblVista.SetColumnSpan(lst[i], 1);
                if (visible)
                    lblT[i].Text = titulos[i];
            }
            if (n < 3)
            {
                tblVista.SetColumnSpan(lblT[n - 1], 4 - n);
                tblVista.SetColumnSpan(lst[n - 1], 4 - n);
            }
            tblVista.Visible = true;
            pnlCarrusel.Visible = false;
        }

        private static void Llenar(ListBox lista, ColaconBicola<Registro> cola)
        {
            lista.BeginUpdate();
            cola.Recorrer(reg => lista.Items.Add(reg.ToString()));
            lista.EndUpdate();
        }

        private void Estado(string mensaje)
        {
            lblEstado.Text = mensaje;
            AjustarExtents();
        }

        private void Mostrar(Pagina? p)
        {
            picImagen.Image = p == null ? null : p.Imagen;
            lblDescripcion.Text = p == null ? "(sin paginas)" : p.Descripcion;
            lblPagina.Text = p == null || carousel == null ? "" : "Pagina " + p.Numero + " de " + carousel.Total;
        }

        // ================== FASES ==================
        private void Fase1_Click(object? sender, EventArgs e)
        {
            try
            {
                string? ruta = ObtenerRuta();
                if (ruta == null) return;

                contenido = FileReader.Leer(ruta);

                Preparar("Fase 1 - Contenido de transmisiones.txt (lineas largas truncadas)");
                string[] lineas = contenido.Split('\n');
                int mostradas = 0;
                lst[0].BeginUpdate();
                for (int i = 0; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;
                    lst[0].Items.Add("L" + (i + 1) + ": " + Descifrador.Vista(lineas[i].TrimEnd('\r'), 70));
                    mostradas++;
                }
                lst[0].EndUpdate();

                Estado("Archivo cargado: " + contenido.Length + " caracteres, " + mostradas + " lineas.");
                btnFase[0].Enabled = false;
                btnFase[1].Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error en Fase 1", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string? ObtenerRuta()
        {
            string porDefecto = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "transmisiones.txt");
            if (File.Exists(porDefecto))
                return porDefecto;

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Selecciona transmisiones.txt";
                dlg.Filter = "transmisiones.txt|transmisiones.txt|Archivos de texto|*.txt";
                return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
            }
        }

        private void Fase2_Click(object? sender, EventArgs e)
        {
            try
            {
                var r = ChannelEnqueuer.Encolar(contenido, out int invalidas);
                canal1 = r.canal1;
                canal2 = r.canal2;
                canal3 = r.canal3;

                Preparar("Canal 1 (" + canal1.Cantidad + ")",
                         "Canal 2 (" + canal2.Cantidad + ")",
                         "Canal 3 (" + canal3.Cantidad + ")");
                Llenar(lst[0], canal1);
                Llenar(lst[1], canal2);
                Llenar(lst[2], canal3);

                Estado("Registros encolados. Lineas invalidas: " + invalidas);
                btnFase[1].Enabled = false;
                btnFase[2].Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error en Fase 2", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Fase3_Click(object? sender, EventArgs e)
        {
            if (canal1 == null || canal2 == null || canal3 == null) return;

            var r = RoundRobinSimulator.Simular(canal1, canal2, canal3, out int inversiones);
            colaGuardado = r.colaGuardado;
            colaEliminados = r.colaEliminados;

            Preparar("colaGuardado (" + colaGuardado.Cantidad + ")",
                     "colaEliminados (" + colaEliminados.Cantidad + ")");
            Llenar(lst[0], colaGuardado);
            Llenar(lst[1], colaEliminados);

            Estado("Round Robin terminado: los 3 canales quedaron vacios. Inversiones aplicadas: " + inversiones);
            btnFase[2].Enabled = false;
            btnFase[3].Enabled = true;
        }

        private void Fase4_Click(object? sender, EventArgs e)
        {
            if (colaEliminados == null) return;

            int total = colaEliminados.Cantidad;
            Preparar("colaEliminados - pendientes de destruccion (" + total + ")");
            Llenar(lst[0], colaEliminados);
            AjustarExtents();
            Refresh(); // que se vea la lista antes del cuadro de confirmacion

            DialogResult resp = MessageBox.Show(this,
                "Se destruiran " + total + " registros. Esta accion vacia la cola.\n\nConfirmar destruccion?",
                "Confirmar destruccion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp != DialogResult.Yes)
            {
                Estado("Destruccion cancelada. Pulsa de nuevo la Fase 4 para confirmar.");
                return;
            }

            string reporte = Destroyer.Destruir(colaEliminados);
            Preparar("Reporte de destruccion");
            foreach (string linea in reporte.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                lst[0].Items.Add(linea);

            Estado("Cola de eliminados vaciada.");
            btnFase[3].Enabled = false;
            btnFase[4].Enabled = true;
        }

        private void Fase5_Click(object? sender, EventArgs e)
        {
            if (colaGuardado == null) return;

            try
            {
                var r = StoryBuilder.Construir(colaGuardado, out int imagenesInvalidas);
                bicolaPaginas = r.bicolaPaginas;
                audioBase64 = r.audiobase64;

                Preparar("Paginas construidas (" + bicolaPaginas.Cantidad + ")");
                lst[0].BeginUpdate();
                bicolaPaginas.Recorrer(p => lst[0].Items.Add(
                    "Pagina " + p.Numero + " | imagen: " +
                    (p.Imagen == null ? "ninguna" : p.Imagen.Width + "x" + p.Imagen.Height) +
                    " | " + Descifrador.Vista(p.Descripcion, 90)));
                lst[0].EndUpdate();

                Estado("Historia construida. Audio de fondo: " + (audioBase64.Length > 0 ? "si" : "no"));
                btnFase[4].Enabled = false;
                btnFase[5].Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error en Fase 5", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Fase6_Click(object? sender, EventArgs e)
        {
            if (bicolaPaginas == null) return;

            carousel = new Carousel(bicolaPaginas, audioBase64);
            AudioPlayer.Fijarvolumen(barraVolumen.Value);
            tblVista.Visible = false;
            pnlCarrusel.Visible = true;
            Mostrar(carousel.Actual());

            Estado("Usa los botones o las flechas del teclado (<- / ->).");
            btnFase[5].Enabled = false;
            Focus();
        }
    }

    // Boton con tema
    internal class BotonNeon : Button
    {
        private static readonly Color Rosa = Color.FromArgb(255, 79, 163);
        private static readonly Color Morado = Color.FromArgb(142, 63, 208);
        private static readonly Color Naranja = Color.FromArgb(255, 140, 66);

        private bool resaltado, encima, presionado;

        // Resaltado = estado "activo" del boton (ej. silenciado): se pinta en naranja
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Resaltado
        {
            get { return resaltado; }
            set { resaltado = value; Invalidate(); }
        }

        public BotonNeon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { encima = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { encima = false; presionado = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) presionado = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { presionado = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = ClientRectangle;
            if (r.Width < 8 || r.Height < 4) return;

            Color acento = resaltado ? Naranja : Rosa;
            Color fondo, borde, texto;
            if (!Enabled)
            {
                fondo = Color.FromArgb(24, 16, 32);
                borde = Color.FromArgb(72, 48, 98);
                texto = Color.FromArgb(150, 140, 168);      // gris lila legible
            }
            else if (presionado)
            {
                fondo = Color.FromArgb(110, 35, 100);
                borde = acento;
                texto = Color.White;
            }
            else if (encima)
            {
                fondo = Color.FromArgb(70, 28, 78);
                borde = acento;
                texto = Color.White;
            }
            else
            {
                fondo = Color.FromArgb(34, 21, 48);
                borde = acento;
                texto = resaltado ? Naranja : Color.FromArgb(240, 236, 245);
            }

            using (SolidBrush b = new SolidBrush(fondo))
                g.FillRectangle(b, r);
            using (Pen p = new Pen(borde, 1f))
                g.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);

            if (Enabled)
            {
                Rectangle franja = new Rectangle(0, 0, 5, r.Height);
                using (LinearGradientBrush br = new LinearGradientBrush(franja, acento, Morado, LinearGradientMode.Vertical))
                    g.FillRectangle(br, 0, 0, 4, r.Height);
            }

            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            switch (TextAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    f |= TextFormatFlags.Left;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    f |= TextFormatFlags.Right;
                    break;
                default:
                    f |= TextFormatFlags.HorizontalCenter;
                    break;
            }
            Rectangle rt = new Rectangle(r.X + 14, r.Y, Math.Max(1, r.Width - 22), r.Height);
            TextRenderer.DrawText(g, Text, Font, rt, texto, f);

            if (Focused && ShowFocusCues)
            {
                using (Pen p = new Pen(Morado) { DashStyle = DashStyle.Dot })
                    g.DrawRectangle(p, 3, 3, r.Width - 7, r.Height - 7);
            }
        }
    }

    // Barra de volumen propia: pista con degradado rosa -> morado, perilla y porcentaje.
    // Misma interfaz que TrackBar: Minimum, Maximum, Value, TabStop y evento Scroll (solo por accion del usuario).
    internal class BarraVolumen : Control
    {
        private static readonly Color Rosa = Color.FromArgb(255, 79, 163);
        private static readonly Color Morado = Color.FromArgb(142, 63, 208);
        private static readonly Color Gris = Color.FromArgb(150, 150, 160);
        private static readonly Color Texto = Color.FromArgb(240, 236, 245);

        private const int ReservaTexto = 56;   // espacio a la derecha para "100%"
        private const int Margen = 14;         // espacio a los lados de la pista

        private int minimo = 0, maximo = 100, valor = 100;
        private bool silenciada, arrastrando, encima;

        public event EventHandler? Scroll;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Minimum { get { return minimo; } set { minimo = value; Invalidate(); } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Maximum { get { return maximo; } set { maximo = value; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Value
        {
            get { return valor; }
            set
            {
                int v = Math.Max(minimo, Math.Min(maximo, value));
                if (v != valor) { valor = v; Invalidate(); }
            }
        }

        // Silenciada = la barra se pinta apagada (gris)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Silenciada
        {
            get { return silenciada; }
            set { silenciada = value; Invalidate(); }
        }

        public BarraVolumen()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Cursor = Cursors.Hand;
            BackColor = Color.FromArgb(11, 7, 16);
        }

        private float XIzq { get { return Margen; } }
        private float XDer { get { return Math.Max(XIzq + 10f, Width - ReservaTexto - Margen); } }
        private float XPulgar
        {
            get { return XIzq + (XDer - XIzq) * (valor - minimo) / Math.Max(1, maximo - minimo); }
        }

        protected override void OnMouseEnter(EventArgs e) { encima = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { encima = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = true;
                Capture = true;
                Mover(e.X);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (arrastrando) Mover(e.X);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            arrastrando = false;
            Capture = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        private void Mover(int x)
        {
            float t = (x - XIzq) / (XDer - XIzq);
            t = Math.Max(0f, Math.Min(1f, t));
            int nuevo = minimo + (int)Math.Round(t * (maximo - minimo));
            if (nuevo == valor) { Invalidate(); return; }
            valor = nuevo;
            Invalidate();
            if (Scroll != null) Scroll(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float y = Height / 2f;
            float xi = XIzq, xd = XDer, xp = XPulgar;

            // pista
            using (Pen p = new Pen(Color.FromArgb(48, 30, 66), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(p, xi, y, xd, y);

            // parte llena
            if (xp - xi >= 1f)
            {
                Color c1 = silenciada ? Color.FromArgb(105, 100, 115) : Rosa;
                Color c2 = silenciada ? Color.FromArgb(70, 66, 80) : Morado;
                using (LinearGradientBrush br = new LinearGradientBrush(new PointF(xi, y), new PointF(xp, y), c1, c2))
                using (Pen p = new Pen(br, 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(p, xi, y, xp, y);
            }

            // perilla (con halo al pasar el mouse o arrastrar)
            Color anillo = silenciada ? Gris : Rosa;
            if (arrastrando || encima)
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(70, anillo)))
                    g.FillEllipse(halo, xp - 13f, y - 13f, 26f, 26f);
            using (SolidBrush b = new SolidBrush(Texto))
                g.FillEllipse(b, xp - 8f, y - 8f, 16f, 16f);
            using (Pen p = new Pen(anillo, 2.5f))
                g.DrawEllipse(p, xp - 8f, y - 8f, 16f, 16f);

            // porcentaje
            Rectangle rt = new Rectangle(Width - ReservaTexto, 0, ReservaTexto - 4, Height);
            TextRenderer.DrawText(g, valor + "%", Font, rt, silenciada ? Gris : Texto,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }
}