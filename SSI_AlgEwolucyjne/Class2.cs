using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SSI_AlgEwolucyjne
{
    internal class Class2
    {
        double F(double x1, double x2)
        {
            return Math.Sin(x1 * 0.05) + Math.Sin(x2 * 0.05)
                + 0.4 * Math.Sin(x1 * 0.15) * Math.Sin(x2 * 0.15);
        }

        public List<(int i, int nr, double x1, double x2, double y)> GlownyProgram(
            int n = 4, double rin = 0.2, double rg = 0.3,
            double rl = 0.3, int iteracje = 30)
        {
            Random rand = new Random();
            var wynik = new List<(int i, int nr, double x1, double x2, double y)>();

            double[] x1 = new double[n], x2 = new double[n];
            double[] v1 = new double[n], v2 = new double[n];
            double[] l1 = new double[n], l2 = new double[n];

            double g1 = 0, g2 = 0;
            double najlepszy = double.MinValue;

            for (int j = 0; j < n; j++)
            {
                x1[j] = rand.NextDouble() * 100;
                x2[j] = rand.NextDouble() * 100;
                l1[j] = x1[j];
                l2[j] = x2[j];
            }

            for (int i = 0; i <= iteracje; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double y = F(x1[j], x2[j]);

                    if (y > F(l1[j], l2[j]))
                    {
                        l1[j] = x1[j];
                        l2[j] = x2[j];
                    }

                    if (y > najlepszy)
                    {
                        najlepszy = y;
                        g1 = x1[j];
                        g2 = x2[j];
                    }

                    wynik.Add((i, j + 1, x1[j], x2[j], y));
                }

                if (i == iteracje) break;

                for (int j = 0; j < n; j++)
                {
                    double r1 = rand.NextDouble();
                    double r2 = rand.NextDouble();

                    v1[j] = v1[j] * rin + (g1 - x1[j]) * rg * r1
                          + (l1[j] - x1[j]) * rl * r2;

                    v2[j] = v2[j] * rin + (g2 - x2[j]) * rg * r1
                          + (l2[j] - x2[j]) * rl * r2;

                    x1[j] = Math.Clamp(x1[j] + v1[j], 0, 100);
                    x2[j] = Math.Clamp(x2[j] + v2[j], 0, 100);
                }
            }

            return wynik;
        }
    }
}
