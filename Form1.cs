using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _23
{
    public partial class Form1 : Form
    {
        private bool drawGraph = false;

        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            drawGraph = true;
            Refresh();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (!drawGraph)
                return;

            double a, b;

            if (!double.TryParse(textBoxA.Text, out a))
                return;

            if (!double.TryParse(textBoxB.Text, out b))
                return;

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;

            Pen axisPen = new Pen(Color.Black, 2);

            g.DrawLine(axisPen, 0, cy, ClientSize.Width, cy);
            g.DrawLine(axisPen, cx, 0, cx, ClientSize.Height);

            Pen curvePen = new Pen(Color.Red, 2);

            double scale = 20;

            PointF? prev = null;

            for (double t = 0; t <= 20 * Math.PI; t += 0.01)
            {
                double x =
                    (a + b) * Math.Cos(t) -
                    b * Math.Cos(((a / b) + 1) * t);

                double y =
                    (a + b) * Math.Sin(t) -
                    b * Math.Sin(((a / b) + 1) * t);

                PointF p = new PointF(
                    (float)(cx + x * scale),
                    (float)(cy - y * scale));

                if (prev != null)
                {
                    g.DrawLine(curvePen, prev.Value, p);
                }

                prev = p;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxA_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxB_TextChanged(object sender, EventArgs e)
        {

        }
    }
}