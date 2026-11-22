using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSI_AlgEwolucyjne
{
    internal class Class1
    {
        public List<(int i, double x, double y, double v)> GlownyProgram(
            double v = 10, double w = 1.1, int i = 100,
            double min = 0, double max = 100)
        {
            Random rand = new Random();
            List<(int i, double x, double y, double v)> wynik = new();

            double x = min + rand.NextDouble() * (max - min);
            double y = Math.Sin(x / 10) * Math.Sin(x / 200);

            wynik.Add((0, x, y, v));

            for (int j = 1; j <= i; j++)
            {
                double xpot = x + (rand.NextDouble() * 2 - 1) * v;
                xpot = Math.Clamp(xpot, 0, 100);

                double ypot = Math.Sin(xpot / 10) * Math.Sin(xpot / 200);

                if(ypot >= y)
                {
                    x = xpot;
                    y = ypot;
                    v = v * w;
                }
                else
                {
                    v = v / w;
                }

                wynik.Add((j, x, y, v));
            }

            return wynik;
        }
    }
}
