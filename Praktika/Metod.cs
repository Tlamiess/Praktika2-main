using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Praktika
{
    public partial class Metod : Form
    {// ===== ФУНКЦИЯ =====
        double F(double x)
        {
            return x * x * x - x - 2; // если надо — поменяешь
        }

        // ===== МЕТОД ПОЛОВИННОГО ДЕЛЕНИЯ =====
        double Bisection(double a, double b, double eps, int maxIter, out int iter)
        {
            iter = 0;

            if (F(a) * F(b) >= 0)
                throw new Exception("Нет корня на отрезке");

            double c = 0;

            while ((b - a) / 2 > eps && iter < maxIter)
            {
                c = (a + b) / 2;

                if (F(c) == 0)
                    break;

                if (F(a) * F(c) < 0)
                    b = c;
                else
                    a = c;

                iter++;
            }

            return (a + b) / 2;
        }

        // ===== МЕТОД ХОРД =====
        double HordMethod(double a, double b, double eps, int maxIter, out int iter)
        {
            iter = 0;
            double x = a;

            while (iter < maxIter)
            {
                if (Math.Abs(F(b) - F(a)) < 1e-12)
                    throw new Exception("Деление на ноль");

                x = b - F(b) * (b - a) / (F(b) - F(a));

                if (Math.Abs(F(x)) < eps)
                    break;

                a = b;
                b = x;

                iter++;
            }

            return x;
        }
        public Metod()
        {
            InitializeComponent();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Program1 f2 = new Program1();
            f2.Show();
        }

        private void Onas_Click(object sender, EventArgs e)
        {
            this.Hide();
            OMne f2 = new OMne();
            f2.Show();
        }

        private void Nyton_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Praktik.MetodNyton().Show();
        }

        private void PolDel_Click(object sender, EventArgs e)
        {
            this.Hide();
            new PolDelForm().Show();
        }


        private void Hord_Click(object sender, EventArgs e)
        {
            this.Hide();
            new HordForm().Show();
        }

        private void Iteraction_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Praktik.MetodIteraction().Show();
        }

    }
}
    
