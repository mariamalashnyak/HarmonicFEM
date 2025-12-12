
using Accord.Math;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HarmonicFEM.Classes
{
    class LinealAproksimation
    {
        private Functions f = new Functions();

        private const double x1 = 0;
        private const double xn = 1;
        private double alpha = Math.Pow(10, 28);
        private double u0 = 0;

        public int N;

        public int prevN = 0;
        private int startN;
        private double startEn = 0.0;
        private double uNv = 0.0;
        private double eNv = 0.0;

        private double[] xi;
        private double[] new_xi;

        private double[] q;
        private List<double> allCeh = new List<double>();
        public double[] ev; 
        public double[] eta; 
        private double[,] firstMatrix = new double[2, 2] { { 1.0, -1.0 }, { -1.0, 1.0 } };
        private double[,] thirdMatrix = new double[2, 2] { { 2/3.0, 1.0/3 }, { 1.0/3, 2 / 3.0 } };
        private double accuracy = Functions.accuracy;
        private double omega = Functions.omega;
        private double prev_min;
        double[] qder;
        public LinealAproksimation(int _N)
        {
            N = _N;
            xi = new double[N + 1];
            startN = N;

            q = new double[N + 1];
            qder = new double[N];
      
            aproksimation();
            calcU();
            normaEv();
            normaUv();
        
        }

        private void aproksimation()
        {
            double h = (xn - x1) / (N);
            xi[0] = x1;
            for (int i = 1; i <= N; i++)
            {
                xi[i] = x1 + i * h;
            }
        }

        public double[,] GetMatrix()
        {
            double[,] matrix = new double[N + 1, N + 1];
            double h = xi[1] - xi[0];
            double hp = 0;

            matrix[0, 0] = (f.calcMu(xi[0] + h / 2) / h - f.calcBeta(xi[0] + h / 2) / 2
                + (f.calcSigma(xi[0] + h / 2) - omega * omega) * h / 3) + alpha;
            matrix[0, 1] = -f.calcMu(xi[0] + h / 2) / h + f.calcBeta(xi[0] + h / 2) / 2
                    + (f.calcSigma(xi[0] + h / 2) - omega * omega) * h / 6;
            matrix[1, 0] = matrix[0, 1];
            for (int i = 1; i < N; ++i)
            {
                h = xi[i + 1] - xi[i];
                hp = xi[i] - xi[i - 1];

                matrix[i, i - 1] = -f.calcMu(xi[i - 1] + hp / 2) / hp - f.calcBeta(xi[i - 1] + hp / 2) / 2
                                   + (f.calcSigma(xi[i - 1] + hp / 2) - omega * omega) * hp / 6;

                matrix[i, i] = f.calcMu(xi[i - 1] + hp / 2) / hp + f.calcBeta(xi[i - 1] + hp / 2) / 2
                    + (f.calcSigma(xi[i - 1] + hp / 2) - omega * omega )* hp / 3 +
                    f.calcMu(xi[i] + h / 2) / h - f.calcBeta(xi[i] + h / 2) / 2 
                    + (f.calcSigma(xi[i] + h / 2) - omega * omega )* h / 3;

                matrix[i, i + 1] = -f.calcMu(xi[i] + h / 2) / h + f.calcBeta(xi[i] + h / 2) / 2
                              + (f.calcSigma(xi[i] + h / 2) - omega * omega )* h / 6;
            }

            hp = xi[N] - xi[N - 1];

            matrix[N - 1, N] = -f.calcMu(xi[N - 1] + hp / 2) / hp - f.calcBeta(xi[N - 1] + hp / 2) / 2
                + (f.calcSigma(xi[N - 1] + hp / 2) - omega * omega) * hp / 6;
            matrix[N, N] = f.calcMu(xi[N - 1] + hp / 2) / hp + f.calcBeta(xi[N - 1] + hp / 2) / 2
            //    + (f.calcSigma(xi[N - 1] + hp / 2) - omega * omega )* hp / 3;
          +(f.calcSigma(xi[N - 1] + hp / 2) - omega * omega) * hp / 3 + alpha; // вільна права границя
            matrix[N, N - 1] = matrix[N - 1, N];
            return matrix;
        }
        public double[] GetVector()
        {
            double[] vector = new double[N + 1];

            double h = xi[1] - xi[0];
             vector[0] = 0.5 * h * f.calcF(xi[0] + h / 2);
            double hp = 0;
            for (int i = 1; i < N; ++i)
            {
                hp = xi[i] - xi[i - 1];
                h = xi[i + 1] - xi[i];
                vector[i] = 0.5 * (hp * f.calcF(xi[i - 1] + hp / 2) + h * f.calcF(xi[i] + h / 2));
                }
                   hp = xi[N] - xi[N - 1];
            vector[N] = 0.5 * hp * f.calcF(xi[N - 1] + hp / 2);
            return vector;
        }

        private void calcU()
        {
            q = Matrix.Solve(GetMatrix(), GetVector());
            for (int i = 1; i < q.Length; ++i)
            {
                qder[i - 1] = (q[i] - q[i - 1]) / (xi[i] - xi[i - 1]);
            }
        }

        private double calcE(int i)
        {
            double h = xi[i + 1] - xi[i];
            double dq = (q[i + 1] - q[i]) / h;
            double fb = 2 * h * f.calcF(xi[i] + h / 2) / 3.0;
            double cbb = 16 * f.calcMu(xi[i] + h / 2) / (3 * h) +
                                   8 * (f.calcSigma(xi[i] + h / 2) - omega * - omega) * h / 15.0;
            double cub = 2 * h * (f.calcBeta(xi[i] + h) * dq +
                                   (f.calcSigma(xi[i] + h) - omega * - omega) * (q[i] + q[i + 1]) / 2.0) / 3.0;
            double lambda = (fb - cub) / cbb;
            return lambda * lambda * cbb;
        }
        public double normaEv() 
        {
            ev = new double[N];
            double nc = 0;
            for (int ie = 0; ie < N; ie++)
            {
                ev[ie] = calcE(ie);
                nc += ev[ie];
            }
            eNv = nc;
            return Math.Sqrt(nc);
        }
        
        public double normaUv()
        {
            double nr = 0;

            for (int i = 0; i < N+1; i++)
                nr += GetVector()[i] * q[i];
            nr = Math.Abs(nr);
            uNv = nr;
            return Math.Sqrt(nr);
        }
        
        private double mistakeIndicator(int j)
        {
           
          double result;

        result = (ev[j] * Math.Sqrt(N) * 100) / Math.Sqrt(uNv + eNv);
            if (N == startN)
            {
                startEn = Math.Sqrt(eNv);
            }
            allCeh.Add(result);

            return result;
        }

        public void nextstep()
        {
            prevN = N;
            new_xi = xi;
            var newN = N;
            List<double> nx = new List<double>();

            var xil = new List<double>();
            for (int i = 0; i < N; i++)
            {
                if (mistakeIndicator(i) > accuracy)
                {
                    nx.Add((new_xi[i] + new_xi[i + 1]) / 2);
                    newN++;
                }
            }

            if (newN != N)
            {
                nx.AddRange(xi);
                nx.Sort();
                new_xi = nx.ToArray();
                N = newN;

                xi = new_xi;
                q = new double[N + 1];
                qder = new double[N + 1];
             
                calcU();
                normaEv();
                normaUv();
            }
          
        }


        public double[] getXi()
        {
            return xi;
        }

        public double[] getQ()
        {
            return q;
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
            return Tuple.Create(Math.Sqrt(eNv), Math.Sqrt(uNv));
        }

        public double getGlobalMistake()
        {
            return ((Math.Sqrt(eNv)/ Math.Sqrt(uNv)) * 100);
        }

        public Tuple<double, double> getVars()
        {
            double p;
            if (N == startN)
            {
                p = 0;
            }
            else
            {
                p = (Math.Log(startEn, 2) - Math.Log(eNv, 2)) / (Math.Log(N, 2) - Math.Log(startN, 2));
            }

            return Tuple.Create(p, allCeh.Max());
        }
        public void normarRoh1()
        {
           for (int i = 400; i < 1000; i++)
            {
                double om = i / 10.0;
                Console.WriteLine(" ro =" + om + "  NormaRoh= " +
                    (normaUv() * normaUv() - om * om * normaUh() * normaUh()));
            }
        }
        public double normaUh()
        {
            double h, nr = 0;
            double[] rv = new double[2];
            for (int ie = 0; ie < N; ie++) 
            {
                h = xi[ie + 1] - xi[ie];
                double ks = h / 2.0;
                for (int i = 0; i < 2; i++)
                {
                    rv[i] = 0;
                    for (int j = 0; j < 2; j++)
                        rv[i] += thirdMatrix[i, j] * q[ie + j];
                }
                for (int i = 0; i < 2; i++)
                    nr += ks * rv[i] * q[ie + i];
            }

            return Math.Sqrt(nr);
        }
    }
}
