using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Expediente_cifrado.UI
{
    public class FormPortada : Form
    {
        private static readonly string[] Integrantes =
        {
            "Jose Gomez  -  C.I: 32.396.501",
            "Andres Salazar - C.I:31.648.875",
        };

        // ===== Paleta estilo GTA VI  =====
        private static readonly Color Fondo = Color.FromArgb(11, 7, 16);
        private static readonly Color Rosa = Color.FromArgb(255, 79, 163);
        private static readonly Color Morado = Color.FromArgb(142, 63, 208);
        private static readonly Color Bronce = Color.FromArgb(214, 126, 76);
        private static readonly Color Gris = Color.FromArgb(150, 150, 160);
        private static readonly Color Texto = Color.FromArgb(240, 236, 245);

        public FormPortada()
        {
            Text = "Expediente cifrado - Portada";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(640, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Fondo;

            // Fondo en degradado 
            PanelDegradado fondo = new PanelDegradado { Dock = DockStyle.Fill };

            EtiquetaDegradada titulo = new EtiquetaDegradada
            {
                Text = "ARCHIVOS LEÓNIDA",
                Color1 = Rosa,
                Color2 = Morado,
                Font = new Font("Consolas", 24, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 80,
            };

            Label sub = new Label
            {
                Text = "Descifrado de transmisiones interceptadas",
                ForeColor = Gris,
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 11),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60,
            };

            Label cabecera = new Label
            {
                Text = "ANALISTAS:",
                ForeColor = Bronce,
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                AutoSize = false,
                Left = 60,
                Top = 170,
                Width = 520,
                Height = 26,
            };

            Label lista = new Label
            {
                Text = string.Join(Environment.NewLine + Environment.NewLine, Integrantes),
                ForeColor = Texto,
                BackColor = Color.Transparent,
                Font = new Font("Consolas", 12),
                AutoSize = false,
                Left = 60,
                Top = 200,
                Width = 520,
                Height = 130,
            };

            // Boton: fondo magenta oscuro con letras blancas
            Button iniciar = new Button
            {
                Text = "INICIAR DESCIFRADO",
                Font = new Font("Consolas", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(190, 40, 130),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Left = 190,
                Top = 370,
                Width = 260,
                Height = 50,
                DialogResult = DialogResult.OK,
            };
            iniciar.FlatAppearance.BorderColor = Rosa;
            iniciar.FlatAppearance.BorderSize = 2;
            iniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 60, 150);
            iniciar.FlatAppearance.MouseDownBackColor = Morado;

            fondo.Controls.Add(lista);
            fondo.Controls.Add(cabecera);
            fondo.Controls.Add(sub);
            fondo.Controls.Add(titulo);
            fondo.Controls.Add(iniciar);
            Controls.Add(fondo);
            AcceptButton = iniciar;
        }
    }

    // Panel con fondo en degradado vertical
    internal class PanelDegradado : Panel
    {
        public PanelDegradado()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            using (LinearGradientBrush br = new LinearGradientBrush(ClientRectangle, Color.Black, Color.Black, 90f))
            {
                ColorBlend mezcla = new ColorBlend();
                mezcla.Colors = new[]
                {
                    Color.FromArgb(11, 7, 16),
                    Color.FromArgb(32, 13, 52),
                    Color.FromArgb(105, 30, 100),
                    Color.FromArgb(220, 85, 90)
                };
                mezcla.Positions = new[] { 0f, 0.55f, 0.88f, 1f };
                br.InterpolationColors = mezcla;
                e.Graphics.FillRectangle(br, ClientRectangle);
            }
        }
    }

    // Etiqueta con texto en degradado horizontal y sombra (usa la fuente que tenga asignada)
    internal class EtiquetaDegradada : Label
    {
        public Color Color1 = Color.FromArgb(255, 79, 163);
        public Color Color2 = Color.FromArgb(142, 63, 208);

        public EtiquetaDegradada()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            SizeF tam = g.MeasureString(Text, Font);
            if (tam.Width < 1f) return;

            float x = (Width - tam.Width) / 2f;
            float y = (Height - tam.Height) / 2f;
            RectangleF area = new RectangleF(x, y, tam.Width, tam.Height);

            using (SolidBrush sombra = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                g.DrawString(Text, Font, sombra, x + 3f, y + 3f);

            using (LinearGradientBrush br = new LinearGradientBrush(area, Color1, Color2, LinearGradientMode.Horizontal))
                g.DrawString(Text, Font, br, area.Location);
        }
    }
}