using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NCalc;

namespace Praktika
{
    public partial class PolDelForm : Form
    {
        TextBox textFunc, textA, textB, textResult;
        Button btnCalc, btnBack;
        Chart chart;

        public PolDelForm()
        {
            InitializeComponent();
            SetupUI();
        }

        void SetupUI()
        {
            this.Text = "Метод половинного деления";
            this.Size = new Size(950, 520);
            this.BackColor = Color.FromArgb(40, 40, 40);

            Font labelFont = new Font("Segoe UI", 10, FontStyle.Bold);
            Font inputFont = new Font("Segoe UI", 10);

            int xLabel = 20;
            int xInput = 220;
            int y = 30;
            int step = 50;

            // -------- УРАВНЕНИЕ --------
            Label lblFunc = new Label()
            {
                Text = "Уравнение f(x):",
                ForeColor = Color.White,
                Font = labelFont,
                Location = new Point(xLabel, y),
                AutoSize = true
            };

            textFunc = new TextBox()
            {
                Location = new Point(xInput, y),
                Width = 200,
                Font = inputFont
            };

            y += step;

            // -------- НАЧАЛО --------
            Label lblA = new Label()
            {
                Text = "Начало отрезка (a):",
                ForeColor = Color.White,
                Font = labelFont,
                Location = new Point(xLabel, y),
                AutoSize = true
            };

            textA = new TextBox()
            {
                Location = new Point(xInput, y),
                Width = 200,
                Font = inputFont
            };

            y += step;

            // -------- КОНЕЦ --------
            Label lblB = new Label()
            {
                Text = "Конец отрезка (b):",
                ForeColor = Color.White,
                Font = labelFont,
                Location = new Point(xLabel, y),
                AutoSize = true
            };

            textB = new TextBox()
            {
                Location = new Point(xInput, y),
                Width = 200,
                Font = inputFont
            };

            y += step;

            // -------- РЕЗУЛЬТАТ --------
            Label lblResult = new Label()
            {
                Text = "Корень уравнения:",
                ForeColor = Color.White,
                Font = labelFont,
                Location = new Point(xLabel, y),
                AutoSize = true
            };

            textResult = new TextBox()
            {
                Location = new Point(xInput, y),
                Width = 200,
                Font = inputFont,
                ReadOnly = true
            };

            y += step + 10;

            // -------- КНОПКА РЕШИТЬ --------
            btnCalc = new Button()
            {
                Text = "Решить",
                Location = new Point(xLabel, y),
                Width = 400,
                Height = 35,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            y += 50;

            // -------- КНОПКА НАЗАД --------
            btnBack = new Button()
            {
                Text = "Назад",
                Location = new Point(xLabel, y),
                Width = 400,
                Height = 35
            };

            // -------- ПОДПИСЬ ГРАФИКА --------
            Label lblChart = new Label()
            {
                Text = "График введённого уравнения",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(520, 20),
                AutoSize = true
            };

            // -------- ГРАФИК --------
            chart = new Chart();
            chart.Location = new Point(500, 50);
            chart.Size = new Size(420, 380);

            ChartArea area = new ChartArea();
            area.AxisX.Title = "X";
            area.AxisY.Title = "Y";

            area.AxisX.MajorGrid.LineColor = Color.Gray;
            area.AxisY.MajorGrid.LineColor = Color.Gray;

            chart.ChartAreas.Add(area);

            // -------- СОБЫТИЯ --------
            btnCalc.Click += BtnCalc_Click;

            btnBack.Click += (s, e) =>
            {
                this.Hide();
                new Metod().Show();
            };

            // -------- ДОБАВЛЕНИЕ --------
            this.Controls.AddRange(new Control[]
            {
        lblFunc, textFunc,
        lblA, textA,
        lblB, textB,
        lblResult, textResult,
        btnCalc, btnBack,
        lblChart, chart
            });
        }
        double F(double x)
        {
            string expr = textFunc.Text
                .Replace("^", "**")
                .Replace("x", x.ToString(System.Globalization.CultureInfo.InvariantCulture));

            var e = new NCalc.Expression(expr);
            return Convert.ToDouble(e.Evaluate());
        }
        
        double Bisection(double a, double b, double eps)
        {
            while (Math.Abs(b - a) > eps)
            {
                double c = (a + b) / 2;
                if (F(a) * F(c) < 0)
                    b = c;
                else
                    a = c;
            }
            return (a + b) / 2;
        }

        void DrawGraph(double a, double b)
        {
            chart.Series.Clear();

            Series s = new Series("f(x)");
            s.ChartType = SeriesChartType.Line;
            s.BorderWidth = 2;

            double step = (b - a) / 100;

            for (double x = a; x <= b; x += step)
            {
                try
                {
                    s.Points.AddXY(x, F(x));
                }
                catch { }
            }

            chart.Series.Add(s);
        }

        void DrawRoot(double x)
        {
            Series p = new Series();
            p.ChartType = SeriesChartType.Point;
            p.Color = Color.Red;
            p.MarkerSize = 10;

            p.Points.AddXY(x, 0);
            chart.Series.Add(p);
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textA.Text);
                double b = Convert.ToDouble(textB.Text);

                double root = Bisection(a, b, 0.001);

                textResult.Text = "Корень: " + root;

                DrawGraph(a, b);
                DrawRoot(root);
            }
            catch
            {
                MessageBox.Show("Ошибка ввода!");
            }
        }
    }
}