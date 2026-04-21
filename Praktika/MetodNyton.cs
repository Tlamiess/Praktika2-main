using Praktika;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Praktik
{
    public partial class MetodNyton : Form
    {
        public MetodNyton()
        {
            InitializeComponent();
            InitializeComboBox();
        }

        private void InitializeComboBox()
        {
            comboBox1.Items.Add("0: x³ - 12x + 6 = 0");
            comboBox1.Items.Add("1: x³ + 3x² - 24x + 10 = 0");
            comboBox1.Items.Add("2: x³ - 3x² + 3 = 0");
            comboBox1.Items.Add("3: x³ + 3x² - 3 = 0");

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

        private double FDerivative(int index, double x)
        {
            switch (index)
            {
                case 0: return 3 * x * x - 12;
                case 1: return 3 * x * x + 6 * x - 24;
                case 2: return 3 * x * x - 6 * x;
                case 3: return 3 * x * x + 6 * x;
                default: return 0;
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

                double eps = 0.001;
                if (!double.TryParse(textBox4.Text.Replace(".", ","), out eps) || eps <= 0)
                {
                    MessageBox.Show("Точность должна быть положительным числом", "Ошибка");
                    return;
                }

                int maxIter = 100;
                if (!int.TryParse(textBox5.Text, out maxIter) || maxIter <= 0)
                {
                    MessageBox.Show("Максимум итераций должен быть целым положительным числом", "Ошибка");
                    return;
                }

                richTextBox1.Clear();
                richTextBox1.AppendText("=== МЕТОД НЬЮТОНА ===\n\n");
                richTextBox1.AppendText($"Уравнение: {GetFunctionName(funcIndex)} = 0\n");
                richTextBox1.AppendText($"Начальное приближение: x₀ = {x0}\n");
                richTextBox1.AppendText($"Точность: ε = {eps}\n");
                richTextBox1.AppendText($"Макс. итераций: {maxIter}\n\n");

                double x = x0;
                List<double> xs = new List<double> { x0 };
                List<double> ys = new List<double> { F(funcIndex, x0) };
                int iter = 0;
                bool ok = false;

                while (iter < maxIter)
                {
                    double fx = F(funcIndex, x);
                    double dfx = FDerivative(funcIndex, x);

                    if (Math.Abs(dfx) < 1e-10)
                    {
                        richTextBox1.AppendText($"\nОшибка: производная близка к нулю");
                        break;
                    }

                    double xNext = x - fx / dfx;
                    double error = Math.Abs(xNext - x);

                    richTextBox1.AppendText($"Итерация {iter + 1}:\n");
                    richTextBox1.AppendText($"  x_{iter} = {x:F6}\n");
                    richTextBox1.AppendText($"  f(x_{iter}) = {fx:F6}\n");
                    richTextBox1.AppendText($"  f'(x_{iter}) = {dfx:F6}\n");
                    richTextBox1.AppendText($"  x_{iter + 1} = {xNext:F6}\n");
                    richTextBox1.AppendText($"  |Δx| = {error:F6}\n\n");

                    xs.Add(xNext);
                    ys.Add(F(funcIndex, xNext));

                    if (error < eps)
                    {
                        ok = true;
                        x = xNext;
                        break;
                    }

                    x = xNext;
                    iter++;
                }

                if (ok)
                {
                    richTextBox1.AppendText("=== РЕЗУЛЬТАТ ===\n");
                    richTextBox1.AppendText($"Корень: x = {x:F6}\n");
                    richTextBox1.AppendText($"f(x) = {F(funcIndex, x):E}\n");
                    richTextBox1.AppendText($"Итераций: {iter + 1}\n");
                }
                else
                {
                    richTextBox1.AppendText("=== НЕ СОШЛОСЬ ===\n");
                    richTextBox1.AppendText($"Текущее x = {x:F6}\n");
                }

                DrawChart(funcIndex, xs, ys, x0, x);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            textBox4.Text = "0,001";
            textBox5.Text = "100";
            comboBox1.SelectedIndex = 0;
            richTextBox1.Clear();
            chart1.Series.Clear();
            textBox1.Focus();
        }

        private void DrawChart(int funcIndex, List<double> xs, List<double> ys, double x0, double xFinal)
        {
            chart1.Series.Clear();

            double minX = x0, maxX = x0;
            foreach (var val in xs)
            {
                if (val < minX) minX = val;
                if (val > maxX) maxX = val;
            }
            double pad = Math.Max((maxX - minX) * 0.5, 2.0);
            double xMin = minX - pad;
            double xMax = maxX + pad;

            Series sFunc = new Series("f(x)");
            sFunc.ChartType = SeriesChartType.Line;
            sFunc.Color = Color.Blue;
            sFunc.BorderWidth = 2;

            double step = (xMax - xMin) / 400;
            for (double xv = xMin; xv <= xMax; xv += step)
            {
                double yv = F(funcIndex, xv);
                if (yv > 100) yv = 100;
                if (yv < -100) yv = -100;
                sFunc.Points.AddXY(xv, yv);
            }
            chart1.Series.Add(sFunc);

            Series sIter = new Series("Итерации");
            sIter.ChartType = SeriesChartType.Point;
            sIter.Color = Color.Red;
            sIter.MarkerSize = 10;
            sIter.MarkerStyle = MarkerStyle.Circle;

            for (int i = 0; i < xs.Count; i++)
            {
                sIter.Points.AddXY(xs[i], ys[i]);
                sIter.Points[i].Label = $"x{i}";
                sIter.Points[i].LabelForeColor = Color.DarkRed;
            }
            chart1.Series.Add(sIter);

            Series sZero = new Series("y=0");
            sZero.ChartType = SeriesChartType.Line;
            sZero.Color = Color.Gray;
            sZero.BorderDashStyle = ChartDashStyle.Dash;
            sZero.Points.AddXY(xMin, 0);
            sZero.Points.AddXY(xMax, 0);
            chart1.Series.Add(sZero);

            chart1.ChartAreas[0].AxisX.Minimum = xMin;
            chart1.ChartAreas[0].AxisX.Maximum = xMax;
            chart1.ChartAreas[0].AxisX.Title = "x";
            chart1.ChartAreas[0].AxisY.Title = "f(x)";
            chart1.ChartAreas[0].RecalculateAxesScale();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void chart1_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Metod f2 = new Metod();
            f2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Очистка поля начального приближения
            textBox1.Clear();

            // Возврат значений по умолчанию для точности и итераций
            textBox4.Text = "0,001";
            textBox5.Text = "100";

            // Сброс выбора уравнения на первое (x³ - 12x + 6)
            comboBox1.SelectedIndex = 0;

            // Очистка поля результатов
            richTextBox1.Clear();

            // Очистка графика
            chart1.Series.Clear();

            // Установка фокуса на поле ввода x0 для удобства
            textBox1.Focus();
        }
    }
}