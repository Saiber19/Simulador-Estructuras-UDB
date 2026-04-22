using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Form1.cs_
{
    public class NodoVisual
    {
        public string Valor { get; set; }
        public PointF Posicion { get; set; }
        public PointF Destino { get; set; }
        public Color ColorBase { get; set; }

        public NodoVisual(string valor, PointF inicio, Color color)
        {
            Valor = valor;
            Posicion = inicio;
            Destino = inicio;
            ColorBase = color;
        }

        public void ActualizarPosicion()
        {
            float velocidad = 0.12f;
            Posicion = new PointF(
                Posicion.X + (Destino.X - Posicion.X) * velocidad,
                Posicion.Y + (Destino.Y - Posicion.Y) * velocidad
            );
        }

        public void Dibujar(Graphics g, Font fuente)
        {
            Rectangle rect = new Rectangle((int)Posicion.X, (int)Posicion.Y, 80, 45);
            using (LinearGradientBrush lgb = new LinearGradientBrush(rect, Color.FromArgb(60, 60, 80), Color.Black, 45f))
            {
                GraphicsPath path = GetRoundedRect(rect, 10);
                g.FillPath(lgb, path);
                using (Pen p = new Pen(ColorBase, 2)) g.DrawPath(p, path);
            }
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(Valor, fuente, Brushes.White, rect, sf);
        }

        private GraphicsPath GetRoundedRect(Rectangle r, int d)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }
    }

    public partial class Form1 : Form
    {
        Queue<NodoVisual> colaLogica = new Queue<NodoVisual>();
        Stack<NodoVisual> pilaLogica = new Stack<NodoVisual>();
        System.Windows.Forms.Timer animTimer = new System.Windows.Forms.Timer();
        TextBox txtCola, txtPila;
        Panel canvasFIFO, canvasLIFO;

        public Form1()
        {
            this.Text = "Simulador Estructuras Pro";
            this.Size = new Size(1000, 700);
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(20, 20, 30);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tc = new TabControl { Dock = DockStyle.Fill, ItemSize = new Size(200, 45) };

            // --- FIFO ---
            TabPage pgFIFO = new TabPage(" ? COLA (FIFO) ") { BackColor = Color.FromArgb(25, 25, 35) };
            canvasFIFO = new Panel { Dock = DockStyle.Fill };
            canvasFIFO.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (var n in colaLogica) n.Dibujar(e.Graphics, new Font("Segoe UI", 11, FontStyle.Bold));
            };
            pgFIFO.Controls.Add(canvasFIFO);
            pgFIFO.Controls.Add(CrearPanelControl(Color.SpringGreen, out txtCola, "INSERTAR", EnqueueAction, DequeueAction, () => VerTope(colaLogica, "Cola")));

            // --- LIFO ---
            TabPage pgLIFO = new TabPage(" ? PILA (LIFO) ") { BackColor = Color.FromArgb(25, 25, 35) };
            canvasLIFO = new Panel { Dock = DockStyle.Fill };
            canvasLIFO.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (var n in pilaLogica) n.Dibujar(e.Graphics, new Font("Segoe UI", 11, FontStyle.Bold));
            };
            pgLIFO.Controls.Add(canvasLIFO);
            pgLIFO.Controls.Add(CrearPanelControl(Color.Cyan, out txtPila, "APILAR", PushAction, PopAction, () => VerTope(pilaLogica.ToList(), "Pila")));

            tc.TabPages.Add(pgFIFO);
            tc.TabPages.Add(pgLIFO);
            this.Controls.Add(tc);

            animTimer.Interval = 20;
            animTimer.Tick += (s, e) => {
                foreach (var n in colaLogica) n.ActualizarPosicion();
                foreach (var n in pilaLogica) n.ActualizarPosicion();
                canvasFIFO.Invalidate();
                canvasLIFO.Invalidate();
            };
            animTimer.Start();
        }

        private Panel CrearPanelControl(Color tema, out TextBox input, string btnAddTxt, Action add, Action remove, Action peek)
        {
            Panel p = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(35, 35, 50) };
            Label lbl = new Label { Text = "DATO:", ForeColor = Color.White, Location = new Point(20, 30), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            input = new TextBox { Location = new Point(75, 28), Width = 120, Font = new Font("Segoe UI", 11), BackColor = Color.FromArgb(20, 20, 30), ForeColor = Color.White };

            p.Controls.Add(lbl); p.Controls.Add(input);
            p.Controls.Add(CrearBoton(btnAddTxt, tema, new Point(210, 22), add));
            p.Controls.Add(CrearBoton("QUITAR", Color.Tomato, new Point(345, 22), remove));
            p.Controls.Add(CrearBoton("TOPE", Color.Gold, new Point(480, 22), peek));
            return p;
        }

        private Button CrearBoton(string t, Color c, Point l, Action a)
        {
            Button b = new Button { Text = t, Location = l, Size = new Size(120, 40), FlatStyle = FlatStyle.Flat, ForeColor = c, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            b.FlatAppearance.BorderColor = c;
            b.Click += (s, e) => a();
            return b;
        }

        private void EnqueueAction()
        {
            if (string.IsNullOrWhiteSpace(txtCola.Text)) return;
            colaLogica.Enqueue(new NodoVisual(txtCola.Text, new PointF(canvasFIFO.Width, 200), Color.SpringGreen));
            txtCola.Clear(); RecalcularCola();
        }

        private void DequeueAction()
        {
            if (colaLogica.Count > 0) { colaLogica.Dequeue(); RecalcularCola(); }
        }

        private void PushAction()
        {
            if (string.IsNullOrWhiteSpace(txtPila.Text)) return;
            pilaLogica.Push(new NodoVisual(txtPila.Text, new PointF(canvasLIFO.Width / 2, -50), Color.Cyan));
            txtPila.Clear(); RecalcularPila();
        }

        private void PopAction()
        {
            if (pilaLogica.Count > 0) { pilaLogica.Pop(); RecalcularPila(); }
        }

        private void RecalcularCola()
        {
            int i = 0; foreach (var n in colaLogica) n.Destino = new PointF(50 + (i++ * 90), 200);
        }

        private void RecalcularPila()
        {
            int i = 0; foreach (var n in pilaLogica) n.Destino = new PointF(canvasLIFO.Width / 2 - 40, 450 - (i++ * 55));
        }

        private void VerTope<T>(IEnumerable<T> lista, string tipo)
        {
            if (!lista.Any()) MessageBox.Show("Vacío");
            else MessageBox.Show("Tope: " + (tipo == "Cola" ? colaLogica.Peek().Valor : pilaLogica.Peek().Valor));
        }
    }
}