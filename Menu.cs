using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS332_IndividualTask1
{
    public partial class Menu : Form
    {
        List<PointF[]> edges = new List<PointF[]>();
        List<PointF[]> triangles = new List<PointF[]>(); 

        MyPolygon currentPolygon = new MyPolygon();
        Pen p;
        Pen trianglePen;

        bool creatingPolygon = false;
        bool showTriangulation = false;


        public Menu()
        {
            InitializeComponent();
            p = new Pen(Brushes.Black, 2);
            trianglePen = new Pen(Brushes.Black, 1);
        }

        public void CreatingPolygon()
        {
            button_ClearPoligon.Visible = !creatingPolygon;
            button_ClearPoligon.Enabled = !creatingPolygon;

            TriangulateButton.Visible = !creatingPolygon;
            TriangulateButton.Enabled = !creatingPolygon;
        }


        private void panel1_Click(object sender, MouseEventArgs e)
        {
            if (creatingPolygon)
            {
                currentPolygon.AddPoint(e.Location);
                panel1.Invalidate();
            }
        }

        private void buttonCreatePolygon_Click(object sender, EventArgs e)
        {
            if (!creatingPolygon)
            {
                creatingPolygon = true;
                button_CreatePolygon.Text = "Готово";
                showTriangulation = false;
                triangles.Clear();
                panel1.Invalidate();
            }
            else
            {
                creatingPolygon = false;
                button_CreatePolygon.Text = "Создать полигон";

                if (currentPolygon.CountPoints() > 0)
                {
                    edges = edges.Union(currentPolygon.Edges).ToList();
                    panel1.Invalidate();
                }
            }
            CreatingPolygon();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Рисуем полигон
            if (currentPolygon.CountPoints() > 0)
            {
                PointF lastPoint = currentPolygon.LastPoint();

                if (currentPolygon.CountPoints() == 1)
                {
                    g.FillEllipse(Brushes.Black, lastPoint.X - 1, lastPoint.Y - 1, 2, 2);
                }
                else
                {
                    foreach (PointF[] edge in currentPolygon.Edges)
                    {
                        g.DrawLine(p, edge[0], edge[1]);
                    }
                }
            }

            if (showTriangulation && triangles.Count > 0)
            {
                DrawTriangulation(g);
            }
        }

        private void DrawTriangulation(Graphics g)
        {

            foreach (var triangle in triangles)
            {
                g.DrawPolygon(trianglePen, triangle);
            }
        }

        private void button_ClearPoligons_Click(object sender, EventArgs e)
        {
            currentPolygon.Clear();
            edges.Clear();
            triangles.Clear();
            showTriangulation = false;
            panel1.Invalidate();

            checkBox1.Enabled = false;
            checkBox1.Visible = false;
        }

        private void TriangulateButton_Click(object sender, EventArgs e)
        {
            if (currentPolygon.CountPoints() < 3)
            {
                MessageBox.Show("Полигон должен содержать как минимум 3 вершины!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                triangles = currentPolygon.TriangulateMonotone();
                showTriangulation = true;

                panel1.Invalidate(); 

                checkBox1.Enabled = false;
                checkBox1.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при триангуляции: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonToggleTriangulation_Click(object sender, EventArgs e)
        {
            if (triangles.Count > 0)
            {
                showTriangulation = !showTriangulation;
                panel1.Invalidate();
            }
            else
            {
                MessageBox.Show("Сначала выполните триангуляцию!", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
        }

    }
}