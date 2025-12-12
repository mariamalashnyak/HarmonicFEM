using System;
using System.Collections.Generic;
using System.Linq;
using Accord.Math;


namespace HarmonicFEM.Classes
{
    class ChisquareAproksimation
    {
        private Functions f = new Functions();

        private const double x1 = 0;
        private const double xn = 1;
        private double alpha = Math.Pow(10, 28);
        private double u0 = 0;
        private bool isFirstRun = true;

        public int N;
        private int startN;
        public int prevN = 0;
        public double startEn;

        private double[] xi;
        private double[] new_xi;

        private double[] q;

        private double accuracy = Functions.accuracy;
        private double omega = Functions.omega;
        private double prev_min;

        double eN = double.MinValue;
        double uN;
        List<double> allCeh = new List<double>();

        private double[,] firstMatrix = new double[3, 3] { { 7.0, -8.0, 1.0 }, { -8.0, 16.0, -8.0 }, { 1.0, -8.0, 7.0 } };
        private double[,] secondMatrix = new double[3, 3] { { -3.0, 4.0, -1.0 }, { -4.0, 0.0, 4.0 }, { 1.0, -4.0, 3.0 } };
        private double[,] thirdMatrix = new double[3, 3] { { 4.0, 2.0, -1.0 }, { 2.0, 16.0, 2.0 }, { -1.0, 2.0, 4.0 } };
        private double[] vector = new double[3] { 1.0, 4.0, 1.0 };

        public ChisquareAproksimation(int _N)
        {
            N = _N;
            startN = N;

            xi = new double[N + 1];
            q = new double[(2 * N) + 1];

            firstAproksimation();
            calcU();
        }

        private void firstAproksimation()
        {
            double h = (xn - x1) / (N);
            xi[0] = x1;
            for (int i = 1; i < N; i++)
            {
                xi[i] = x1 + (i * h);
            }
            xi[N] = 1;
        }

        private double[,] calcMatrix(double h, double x)
        {
            var fr = firstMatrix.Multiply((f.calcMu(x) / (3.0 * h)));
            var sc = secondMatrix.Multiply((f.calcBeta(x) / 6.0));
            var th = thirdMatrix.Multiply(((f.calcSigma(x)- omega*omega) * h) / 30.0);
            return fr.Add(sc).Add(th);
        }

        private double[] calcVector(double h, double x)
        {
            return vector.Multiply((f.calcF(x) * h) / 6.0);
        }

        private double[,] getMatrix()
        {
            double[,] result = new double[(2 * N) + 1, (2 * N) + 1];
            var mn = 0;
            for (int i = 0; i < N; i++)
            {
                var h = 0.0;

                h = xi[i + 1] - xi[i];
                var matrix = calcMatrix(h, xi[i] + h/2);
                var column = 0;
                for (int j = mn; j < mn + 3; ++j)
                {
                    var row = 0;
                    for (int k = mn; k < mn + 3; k++)
                    {
                        result[j, k] += matrix[column, row];
                        row++;
                    }
                    column++;
                }
                mn += 2;
            }

            result[0, 0] = double.MaxValue;
            result[2 * N, 2 * N] = double.MaxValue; //права границя
            return result;
        }

        private double[] getVector()
        {
            double[] result = new double[(2 * N) + 1];
            var mn = 0;
            for (int i = 0; i < N; i++)
            {
                var h = 0.0;


                h = xi[i + 1] - xi[i];
                var vector = calcVector(h, xi[i] + h/2);
                var row = 0;
                for (int j = mn; j < mn + 3; ++j)
                {
                    result[j] += vector[row];
                    row++;
                }
                mn += 2;
            }
            return result;
        }

        private void calcU()
        {
            q = new double[(2 * N) + 1];
            q = Matrix.Solve(getMatrix(), getVector());
        }

            public double[] returnQ()
        {
            return q;
        }
           
        public double[] getQ()
        {
            double[] qi = new double[N + 1];
            int i = 0;
            int mn = 0;
            while (i <= N)
            {
                qi[i] = (q[mn]);
                i++;
                mn += 2;
            }

            return qi;
        }

        public double[] returnX()
        {
            List<double> x = new List<double>();
            x.AddRange(xi);
            for (int i = 0; i < N; i++)
            {
                x.Add((x[i] + x[i + 1]) / 2);
            }
            x.Sort();
            return x.ToArray();
        }

        public bool check;

        public void nextstep()
        {
            prevN = N;
            new_xi = xi;
            var newN = N;
            List<double> nx = new List<double>();
            var xil = new List<double>();
            int iq = 0;
            for (int i = 0; i < N; i++)
            {
                if (mistakeIndicator(i, iq) > accuracy)
                {
                    nx.Add((new_xi[i] + new_xi[i + 1]) / 2);
                    newN++;
                }
                iq += 2;
            }

            if (newN != N)
            {
                check = true;
                nx.AddRange(xi);
                nx.Sort();
                new_xi = nx.ToArray();
                N = newN;

                xi = new_xi;

                calcU();
                
            }

        }
        public double getMinLeght()
        {
            double leng = 1;
            for (int i = 0; i < xi.Length - 1; i++)
            {
                if (leng > xi[i + 1] - xi[i])
                {
                    leng = xi[i + 1] - xi[i];
                }
            }
            double k = prev_min;
            prev_min = leng;
            return Math.Round(k, 6);
        }
        public Tuple<double, double> getNorms()
        {
            return Tuple.Create(eN, uN);
        }

        public double getGlobalMistake()
        {
            return (eN / uN) * 100;
        }

        public Tuple<double, double> getVars()
        {
            double p;
            if (isFirstRun)
            {
                p = 0;
                isFirstRun = false;
            }
            else
            {
                p = (Math.Log(startEn) - Math.Log(eN)) / (Math.Log(N) - Math.Log(startN));
            }

            return Tuple.Create(p, allCeh.Max());
        }

        public Tuple<double[], double[]> getAllCeh()
        {
            var ceh = allCeh.ToArray();
            List<double> x = new List<double>();
            for (int i = 0; i < ceh.Length; i++)
            {
                x.Add(i);
            }

            var ret = Tuple.Create(ceh, x.ToArray());
            allCeh.Clear();
            return ret;
        }

        private double getLambda(int iq, int i)
        {
            double h = (xi[i + 1] - xi[i]);

            var cbb = (1.0 / 210.0) * ((42.0 * f.calcMu(xi[i] + h/2) / h) +
                (h * (f.calcSigma(xi[i] + h/2)-omega* omega)));
            var cub = (-1.0 / 60.0) * ((4.0 * f.calcBeta(xi[i] + h/2) * (q[iq + 2] - 2.0 * q[iq + 1] + q[iq])) 
                                        + (h * (f.calcSigma(xi[i] + h/2) - omega * omega) * (q[iq + 2] - q[iq])));
            
            return Math.Pow(-1.0 * cub / cbb, 2) * cbb;
        }
        

        private double mistakeIndicator(int it, int iq)
        {
            double result = 0;
            double hi = 0;

            hi = xi[it + 1] - xi[it];
            double unorma = Matrix.Dot(q, getVector());
            unorma = Math.Abs(unorma);
            double ceh = getLambda(iq, it);
            double enorma = 0;

            var qIt = 0;
            for (int i = 0; i < N; ++i)
            {
                enorma += getLambda(qIt, i);
                qIt += 2;
            }
        enorma = Math.Abs(enorma);
            ceh = Math.Abs(ceh);
            result = ((Math.Sqrt(ceh) * Math.Sqrt(N)) / Math.Sqrt(enorma + unorma)) * 100;
            allCeh.Add(result);

            if (N == startN)
            {
                startEn = Math.Sqrt(enorma);
            }
            if (it == N - 1)
            {
                uN = Math.Sqrt(unorma);
                eN = Math.Sqrt(enorma);
            }

            return result;
        }
        
        public double[] getXi()
        {
            return xi;
        }
    }
}
