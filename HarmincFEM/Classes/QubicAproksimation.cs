using System;
using System.Collections.Generic;
using System.Linq;
using Accord.Math;
using System.IO;

namespace HarmonicFEM.Classes
{
    class QubicAproksimation
    {
        private Functions f = new Functions();
        private const double x1 = 0;
        private const double xn = 1;
        private double alpha = Math.Pow(10, 28);
        public int N, N1, Nq; 
        private double  pv=0, ph=0;
        private double[] xi;
        public double[] vectorToSolve;
        private double[,] matrixToSolve;
        public double[] q;
        public double[] ev; 
        public double[] eta;
        private int startN;
        public double startEn;
         double eN; 
        double uN;
         
        private bool isFirstRunv = true;
 
        private double accuracy = Functions.accuracy;
        private double omega = Functions.omega;
        private double prev_min;
        public QubicAproksimation(int _N)
        {
            N = _N;
            N1 = N + 1;
            Nq = 3 * N + 1;
            startN = N;
            xi = new double[N + 1];
            firstAproksimation();
            getmatrix();
            getU();
            normaUv();
            normaEv();
            etaall();
        
        }
        public void nextStep()
        {
            {
                double[] xin = new double[Nq];
                int newN = N, ixin = 0;
                xin[0] = xi[0];
                for (int ie = 0; ie < N; ie++)
                {
                    if (eta[ie] > accuracy)

                    {
                        newN++;
                        ixin++;
                        xin[ixin] = (xi[ie + 1] + xi[ie]) / 2;
                        ixin++;
                        xin[ixin] = xi[ie + 1];
                    }
                    else
                    {
                        ixin++;
                        xin[ixin] = xi[ie + 1];
                    }
                }

                N = newN;
                N1 = N + 1;
                Nq = 3 * N + 1;
                xi = new double[N1];
                for (int i = 0; i < N1; i++)
                    xi[i] = xin[i];
                getmatrix();
                getU();
                normaUv();
                normaEv();
                if (N > startN)
                {
                    pv = (Math.Log(Math.Sqrt(startEn), 2) - Math.Log(Math.Sqrt(eN), 2)) / (Math.Log(N, 2) - Math.Log(startN, 2));
                }

                etaall();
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
        public Tuple<double[], double[]> getAllCeh()
        {
            List<double> x = new List<double>();
            for (int i = 0; i < ev.Length; i++)
            {
                x.Add(i);
            }
            var ret = Tuple.Create(ev, x.ToArray());
            return ret;
        }
        private double[,] getFirstMatrix(int ne)
        {
            double h = xi[ne + 1] - xi[ne];
           
            double[,] matrix = new double[4, 4] {
                { 36.0, 3.0 * h, 3.0 * h, -36.0 },
                { 3.0 * h, 4.0 * h * h, - h * h, -3.0 * h },
                { 3.0 * h, -h * h, 4.0 * h * h,  -3.0 * h },
                { -36.0, -3.0 * h,  -3.0 * h, 36.0}
           };
            return matrix;
        }

        private double[,] getSecondMatrix(int ne)
        {
            double h = xi[ne + 1] - xi[ne];
           
            double[,] matrix = new double[4, 4] {
                { -30.0, 6.0 * h,-6.0 * h,  30.0 },
                { -6.0 * h, 0.0, -h * h,  6.0 * h},
                 {6.0 * h, (h * h),  0.0 , -6.0 * h},             
                { -30.0, -6.0 * h, 6.0 * h,  30.0 }
            };
            return matrix;
        }
        private double[,] getThrirdMatrix(int ne)
        {
            double h = xi[ne + 1] - xi[ne];
           
            double[,] matrix = new double[4, 4] {
                { 156.0, 22.0 * h, -13.0 * h, 54.0},
                { 22.0 * h, 4.0* h * h, -3.0 * h * h, 13.0 * h},
               { -13.0 * h, -3.0 * h * h, 4.0 * h * h, -22.0 * h},                
                 { 54.0, 13.0 * h, -22.0 * h, 156.0}
            };
            return matrix;
        }
        private double[] calcVectorE(int ie)
        {
            double h = xi[ie + 1] - xi[ie];
            double[] vector = new double[4] { 6.0, h, -h, 6.0 };
            return vector;
        }
        public void getmatrix()
        {
            double h, aij;
            double[,] mv, bv, sv;
            double[] fe;
            matrixToSolve = new double[Nq, Nq];
            vectorToSolve = new double[Nq];
            
            for (int ie = 0; ie < N; ie++) 
            {
                h = xi[ie + 1] - xi[ie];
                mv = getFirstMatrix(ie);
                bv = getSecondMatrix(ie);
                sv = getThrirdMatrix(ie);
                fe = calcVectorE(ie);
                double km = f.calcMu(xi[ie] + h / 2) / (30.0 * h),
                          kb = f.calcBeta(xi[ie] + h / 2) / 60.0,
                          ks = ((f.calcSigma(xi[ie] + h / 2) - omega * omega) * h) / 420.0
                           , kf = ((f.calcF(xi[ie] + h / 2) * h) / 12.0);

           
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        aij = km * mv[i, j] + kb * bv[i, j] + ks * sv[i, j];
                        matrixToSolve[3 * ie + i, 3 * ie + j] += aij;
                    }
                     vectorToSolve[3 * ie + i] += fe[i] * kf;
                }
            }
        } 
       
        public void getU()
        {
            q = new double[Nq];
            double[,] matrixToGaus = new double[Nq, Nq];
            double[] vectorToGaus = new double[Nq];
            for (int i = 0; i < Nq; i++)
            {
                for (int j = 0; j < Nq; j++)
                    matrixToGaus[i, j] = matrixToSolve[i, j];
                vectorToGaus[i] = vectorToSolve[i];
            }
            setGran(matrixToGaus, vectorToGaus, Nq); 
            if (!SolveGaus(matrixToGaus, vectorToGaus, q, Nq))
                Console.WriteLine("Rozvazku ne mae!!!");
        }
        public void etaall()
        {
            eta = new double[N];
            double maxv = 0;
            int nie = 0;
            for (int ie = 0; ie < N; ie++)
            {
                eta[ie] = Math.Sqrt((N * ev[ie]) / (eN + uN)) * 100;
                if (maxv < eta[ie])
                { maxv = eta[ie]; nie = ie; }
            }
        }
               public double normaEv() 
        {
            ev = new double[N];
            double nc = 0;
            for (int ie = 0; ie < N; ie++)
            {
                ev[ie] = getCee(ie);
                nc += ev[ie];
            }
            eN = nc;
            if (isFirstRunv)
            {
                startEn = nc; isFirstRunv = false;
            }
            return Math.Sqrt(nc);
        }
       
        public double getCee(int ie) 
        {
            double cee, h = xi[ie + 1] - xi[ie], lab = getLambda(ie),
                cbb = 128 * (12 * f.calcMu(xi[ie] + h / 2) / h + f.calcSigma(xi[ie] + h / 2) * h) / 315;
            cee = lab * lab * cbb;
            return cee;
        }
        public double getLambda(int ie)
        {
            double h = xi[ie + 1] - xi[ie], cub, cmv = 0, cbv = 0, csv = 0, 
                lb = 8 * h * f.calcF(xi[ie] + h / 2) / 15,
              cbb = 128 * (12 * f.calcMu(xi[ie] + h / 2) / h +
              (f.calcSigma(xi[ie] + h / 2) - omega * omega) * h )/315.0
            , lambda;
            double[] mv = { 0, 28, -28, 0 }, bv = { -36, -4 * h, -4 * h, 36 }, sv = { 14, 3 * h, -3 * h, 14 };
            double cm, cb, cs, mu, be, si;

            for (int i = 0; i < 4; i++)
            {
                cm = mv[i] * q[3 * ie + i];
                cmv += cm;
                cb = bv[i] * q[3* ie + i];
                cbv += cb;
                cs = sv[i] * q[3 * ie + i];
                csv += cs;
            }
            mu = f.calcMu(xi[ie] + h / 2);
            be = f.calcBeta(xi[ie] + h / 2);
            si = f.calcSigma(xi[ie] + h / 2);
            cub = (2.0 / 105) * (f.calcMu(xi[ie] + h / 2) * cmv +
                                f.calcBeta(xi[ie] + h / 2) * cbv +
                                (f.calcSigma(xi[ie] + h / 2) - omega * omega) * h * csv);
            lambda = (lb - cub) / cbb;
            return lambda;
        }
        public double normaUv()
        {
            double nr = 0;
           
            for (int i = 0; i < Nq; i++)
                nr += vectorToSolve[i] * q[i];
            nr = Math.Abs(nr);
            uN = nr;
            return Math.Sqrt(nr);
        }
        
        public Tuple<double, double> getNorms()
        {
            return Tuple.Create(normaEv(), normaUv());
        }
        public double[] getXi()
        {
            return xi;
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
                mn += 3;
            }
            return qi;
        }
        public double getGlobalMistake()
        {
            return ( eN  / uN) * 100;
        }
        public Tuple<double, double> getVars()
        {
            return Tuple.Create(pv, eta.Max());
        }
             
        public void printQ()
        {
            string filePath = $"qubicnew{N}.txt";
            using (StreamWriter writerm = new StreamWriter(filePath))
            {
                for (int i = 0; i < Nq; i++)
                {
                    writerm.Write(q[i].ToString("g4") + "\t");
                    Console.Write(q[i].ToString("g6") + "  ");

                }
                Console.WriteLine();
            }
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
        private void setGran(double[,] a, double[] b, int n)
        {
            a[0, 0] = 1.0e28; 
            a[n - 1, n - 1] = alpha; //права границя
            b[n - 1] = 0; //права границя
        }
        public bool SolveGaus(double[,] ar, double[] b, double[] x, int n)
        {
            double mik, amk; int pamk;
            for (int k = 0; k < n; k++) 
            {
                amk = Math.Abs(ar[k, k]);
                pamk = k;
                for (int l = k + 1; l < n; l++)
                    if (Math.Abs(ar[l, k]) > amk)
                    {
                        amk = Math.Abs(ar[l, k]);
                        pamk = l;
                    }
                if (amk < 1e-20)
                {
                    Console.WriteLine(" DetA = 0"); return false;  
                }
                if (pamk != k)
                    obminRadkiv(ar, b, n, k, pamk);

                for (int j = k + 1; j < n; j++)
                {
                    mik = -ar[j, k] / ar[k, k]; 
                    for (int i = k + 1; i < n; i++)
                        ar[j, i] = ar[j, i] + mik * ar[k, i];                     
                    b[j] = b[j] + mik * b[k]; 
                }
            }
            x[n - 1] = b[n - 1] / ar[n - 1, n - 1];
            for (int k = n - 2; k >= 0; k--) 
            {
                double d = 0;
                for (int j = k + 1; j < n; j++)
                    d += ar[k, j] * x[j]; 
                if (ar[k, k] != 0)
                    x[k] = (b[k] - d) / ar[k, k]; 
                else
                {
                    Console.WriteLine("\n Система не має коренів");
                    return false;
                }
            }
            return true;
        }
        
        void obminRadkiv(double[,] ar, double[] b, int n, int k, int m)
        {
            double amk;
            for (int l = 0; l < n; l++)
            {
                amk = ar[k, l];
                ar[k, l] = ar[m, l];
                ar[m, l] = amk;
            }
            amk = b[k]; b[k] = b[m]; b[m] = amk;
        }

    }
}
