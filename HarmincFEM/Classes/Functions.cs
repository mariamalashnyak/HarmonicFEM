using System;
namespace HarmonicFEM.Classes
{
    class Functions
    {

        public static double accuracy = 5.0;
        public static double omega = 0;


        
        ////стрижень
        //public double calcBeta(double x)
        //{
        //    return 0;

        //}
        //public double calcSigma(double x = 0)
        //{
        //    return 0;
        //}
        //public double calcMu(double x = 0)
        //{
        //    return 1.0;
        //}
        //public double calcF(double x)
        //{
        //    return 1;
        //}




        //// телеграфне рівняння
        //private const double a = 0.5;
        //private const double h = 5;
        //public double calcMu(double x)
        //{
        //    return a * a;
        //}
        //public double calcBeta(double x)
        //{
        //    return 0.0;
        //}
        //public double calcSigma(double x)
        //{
        //    return h;
        //}
        //public double calcF(double x)
        //{
        //    return 1.0;
        //}



        //приклад з статті
        public double calcBeta(double x)
        {
            return 3000 * ((2.0 / 3.0) - x);
        }
        public double calcSigma(double x = 0)
        {
            return 0;
        }
        public double calcMu(double x = 0)
        {
            return 1.0;

        }
        public double calcF(double x)
        {
            return 3000.0;
        }

    }
}
