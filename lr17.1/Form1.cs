using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr17._1
{
    public partial class Form1 : Form
    {
        Color color = Color.Red;

        int mode = 1;

        double dx = 5;

        double x0 = 0.0, xn = 400.00;

        double a = 5, b = 100, p = -0.5, k = 2;

        private void comboMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            mode = ((ComboBox)sender).SelectedIndex;
            panelGraf.Invalidate();
        }

        private void btnChooseColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            dlg.Color = color;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                color = dlg.Color;
                panelGraf.Invalidate();
            }
        }

        private void btnRedraw_Click(object sender, EventArgs e)
        {
            a = Convert.ToDouble(txtA.Text);
            b = Convert.ToDouble(txtB.Text);
            k = Convert.ToDouble(txtK.Text);
            p = Convert.ToDouble(txtP.Text);
            panelGraf.Invalidate();
        }

        public Form1()
        {
            InitializeComponent();

            comboMode.SelectedIndex = mode;

            txtA.Text = a.ToString();
            txtB.Text = b.ToString();
            txtK.Text = k.ToString();
            txtP.Text = p.ToString();


            panelGraf.BackColor = Color.White;
            panelGraf.BorderStyle = BorderStyle.FixedSingle;
            panelGraf.Paint += PanelGraf_Paint;
        }

        private double MyFunc(double x)
        {
            if (x == 0)
                return 0;
            else
                return a * Math.Pow(x, -p) * Math.Sin(k * x + b);
        }

        private void PanelGraf_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var client = panelGraf.ClientSize;
            int w = client.Width;
            int h = client.Height;
            if (w <= 0 || h <= 0) return;

            // Соберём точки и найдём ymin/ymax для масштабирования
            var points = new List<PointF>();
            double ymin = double.PositiveInfinity, ymax = double.NegativeInfinity;

            for (double x = x0; x <= xn; x += dx)
            {
                double y = MyFunc(x);
                if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                if (y < ymin) ymin = y;
                if (y > ymax) ymax = y;
                points.Add(new PointF((float)x, (float)y));
            }

            if (points.Count == 0) return;

            // Если функция постоянна — зададим разумный диапазон по Y
            if (Math.Abs(ymax - ymin) < 1e-6)
            {
                ymin -= 1;
                ymax += 1;
            }

            double scaleX = w / (xn - x0);
            double scaleY = h / (ymax - ymin);

            // Вспомогательная трансформация из математического в экранные координаты
            Func<PointF, Point> toScreen = p =>
            {
                int sx = (int)((p.X - x0) * scaleX);
                int sy = (int)(h - (p.Y - ymin) * scaleY);
                return new Point(sx, sy);
            };

            // Отрисовка осей (если они попадают в видимую область)
            using (var axisPen = new Pen(Color.Gray, 1))
            {
                // Ось X (y=0)
                if (0 >= ymin && 0 <= ymax)
                {
                    int y0 = toScreen(new PointF((float)x0, 0)).Y;
                    g.DrawLine(axisPen, 0, y0, w, y0);
                }
                // Ось Y (x=0)
                if (0 >= x0 && 0 <= xn)
                {
                    int x0screen = toScreen(new PointF(0, (float)ymin)).X;
                    g.DrawLine(axisPen, x0screen, 0, x0screen, h);
                }
            }

            // Рисуем функцию
            using (var pen = new Pen(color, 1.5f))
            using (var brush = new SolidBrush(color))
            {
                if (mode == 0) // точки
                {
                    const int r = 3;
                    foreach (var p in points)
                    {
                        var s = toScreen(p);
                        g.FillEllipse(brush, s.X - r, s.Y - r, r * 2, r * 2);
                    }
                }
                else // линия
                {
                    var screenPoints = points.Select(p => toScreen(p)).ToArray();
                    if (screenPoints.Length > 1)
                        g.DrawLines(pen, screenPoints);
                }
            }
        }
    }
}
