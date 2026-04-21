using Praktika;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Praktik
{
    public partial class MetodIteraction : Form
    {
        public MetodIteraction()
        {
            InitializeComponent();
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            comboBox1.Items.Add("x³ - 12x + 6 = 0");
            comboBox1.Items.Add("x³ + 3x² - 24x + 10 = 0");
            comboBox1.Items.Add("x³ - 3x² + 3 = 0");
            comboBox1.Items.Add("x³ + 3x² - 3 = 0");

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;

            textBox1.Text = "0";
            textBox4.Text = "0,001";
            textBox5.Text = "100";
        }

        private double F(int index, double x)
        {
            switch (index)
            {
                case 0: return Math.Pow(x, 3) - 12 * x + 6;
                case 1: return Math.Pow(x, 3) + 3 * Math.Pow(x, 2) - 24 * x + 10;
                case 2: return Math.Pow(x, 3) - 3 * Math.Pow(x, 2) + 3;
                case 3: return Math.Pow(x, 3) + 3 * Math.Pow(x, 2) - 3;
                default: return 0;
            }
        }

        private double Phi(int index, double x)
        {
            switch (index)
            {
                case 0: 
                    return (Math.Pow(x, 3) + 6) / 12.0;

                case 1: 
                    return (Math.Pow(x, 3) + 3 * Math.Pow(x, 2) + 10) / 24.0;

                case 2: 
                    if (Math.Abs(x) < 1e-12) return 1.0;
                    return (Math.Pow(x, 3) + 3) / (3 * x);

                case 3: 
                    if (x > 0)
                    {
                        double arg = (3 - Math.Pow(x, 3)) / 3.0;
                        return arg >= 0 ? Math.Sqrt(arg) : 0.0;
                    }
                    else if (x < -1.8 || Math.Abs(x + 2.532) < 0.6)
                    {
                        double arg = 3 - 3 * Math.Pow(x, 2);
                        return arg >= 0
                            ? Math.Pow(arg, 1.0 / 3.0)
                            : -Math.Pow(-arg, 1.0 / 3.0);
                    }
                    else
                    {
                        if (Math.Abs(x) < 1e-12) return 0;
                        return (3 - Math.Pow(x, 3)) / (3 * x);
                    }

                default: return x;
            }
        }

        private string GetFunctionName(int index)
        {
            string[] names = {
                "x³ - 12x + 6",
                "x³ + 3x² - 24x + 10",
                "x³ - 3x² + 3",
                "x³ + 3x² - 3"
            };
            return names[index];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(textBox1.Text.Replace(".", ","), out double x0))
                {
                    MessageBox.Show("Введите корректное число в поле x0", "Ошибка");
                    return;
                }

                int funcIndex = comboBox1.SelectedIndex;
                if (funcIndex < 0 || funcIndex > 3)
                {
                    MessageBox.Show("Выберите уравнение", "Ошибка");
                    return;
                }

                if (!double.TryParse(textBox4.Text.Replace(".", ","), out double eps) || eps <= 0)
                {
                    MessageBox.Show("Точность должна быть положительным числом > 0", "Ошибка");
                    return;
                }

                if (!int.TryParse(textBox5.Text, out int maxIter) || maxIter <= 0)
                {
                    MessageBox.Show("Максимум итераций должен быть положительным целым числом", "Ошибка");
                    return;
                }

                richTextBox1.Clear();
                richTextBox1.AppendText("=== МЕТОД ИТЕРАЦИЙ ===\n\n");
                richTextBox1.AppendText($"Уравнение: {GetFunctionName(funcIndex)} = 0\n");
                richTextBox1.AppendText($"Начальное приближение: x₀ = {x0:F6}\n");
                richTextBox1.AppendText($"Точность: ε = {eps:F6}\n");
                richTextBox1.AppendText($"Макс. итераций: {maxIter}\n\n");

                richTextBox1.AppendText(" i\t      x_i\t          φ(x_i)\t     |x_{i+1} - x_i|\n");
                richTextBox1.AppendText("---------------------------------------------------------------\n");

                double x = x0;
                List<double> xs = new List<double> { x0 };
                int iter = 0;
                bool converged = false;

                while (iter < maxIter)
                {
                    double phi = Phi(funcIndex, x);
                    double error = Math.Abs(phi - x);

                    richTextBox1.AppendText($"{iter,2}\t{x,10:F6}\t{phi,10:F6}\t{error,10:F6}\n");

                    if (error < eps)
                    {
                        converged = true;
                        x = phi;
                        break;
                    }

                    x = phi;
                    xs.Add(x);
                    iter++;
                }

                if (!converged)
                {
                    double phiLast = Phi(funcIndex, x);
                    double errorLast = Math.Abs(phiLast - x);
                    richTextBox1.AppendText($"{iter,2}\t{x,10:F6}\t{phiLast,10:F6}\t{errorLast,10:F6}\n");
                }

                richTextBox1.AppendText("\n");

                if (converged)
                {
                    richTextBox1.AppendText("=== РЕЗУЛЬТАТ ===\n");
                    richTextBox1.AppendText($"Ответ: {x:F6}\n");           
                    richTextBox1.AppendText($"Итераций: {iter + 1}\n");
                    richTextBox1.AppendText($"f(x) ≈ {F(funcIndex, x):E}\n");
                }
                else
                {
                    richTextBox1.AppendText("=== НЕ СОШЛОСЬ ЗА ЗАДАННОЕ ЧИСЛО ИТЕРАЦИЙ ===\n");
                    richTextBox1.AppendText($"Последнее приближение: {x:F6}\n");
                }

                DrawChart(funcIndex, xs, x);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void DrawChart(int funcIndex, List<double> xs, double xFinal)
        {
            chart1.Series.Clear();

            Series sFunc = new Series("f(x)");
            sFunc.ChartType = SeriesChartType.Line;
            sFunc.Color = Color.Blue;
            sFunc.BorderWidth = 2;

            double minX = xFinal - 5;
            double maxX = xFinal + 5;

            double step = (maxX - minX) / 600;
            for (double xv = minX; xv <= maxX; xv += step)
            {
                double yv = F(funcIndex, xv);
                if (yv > 100) yv = 100;
                if (yv < -100) yv = -100;
                sFunc.Points.AddXY(xv, yv);
            }
            chart1.Series.Add(sFunc);

            Series sFinal = new Series("Корень");
            sFinal.ChartType = SeriesChartType.Point;
            sFinal.Color = Color.Red;
            sFinal.MarkerSize = 12;
            sFinal.MarkerStyle = MarkerStyle.Circle;

            double fFinal = F(funcIndex, xFinal);
            sFinal.Points.AddXY(xFinal, fFinal);

            var point = sFinal.Points[0];
            point.Label = "x";
            point.LabelForeColor = Color.DarkRed;

            chart1.Series.Add(sFinal);

            Series sZero = new Series("y=0");
            sZero.ChartType = SeriesChartType.Line;
            sZero.Color = Color.Gray;
            sZero.BorderDashStyle = ChartDashStyle.Dash;
            sZero.Points.AddXY(minX, 0);
            sZero.Points.AddXY(maxX, 0);
            chart1.Series.Add(sZero);

            chart1.ChartAreas[0].AxisX.Minimum = minX;
            chart1.ChartAreas[0].AxisX.Maximum = maxX;
            chart1.ChartAreas[0].AxisX.Title = "x";
            chart1.ChartAreas[0].AxisY.Title = "f(x)";
            chart1.ChartAreas[0].RecalculateAxesScale();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Metod f2 = new Metod();
            f2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox4.Text = "0,001";
            textBox5.Text = "100";
            comboBox1.SelectedIndex = 0;
            richTextBox1.Clear();
            chart1.Series.Clear();
            textBox1.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}