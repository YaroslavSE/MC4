using System;
using System.Collections.Generic;
using System;
public static class LinearSolver
{
    // Solve Ax = b using Gaussian elimination (A is n x n)
    public static double[] Solve(double[,] A, double[] b)
    {
        int n = b.Length;
        double[,] M = new double[n, n + 1];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++) M[i, j] = A[i, j];
            M[i, n] = b[i];
        }


        for (int i = 0; i < n; i++)
        {
            // pivot
            int max = i;
            for (int k = i + 1; k < n; k++)
                if (Math.Abs(M[k, i]) > Math.Abs(M[max, i])) max = k;
            if (Math.Abs(M[max, i]) < 1e-12) throw new Exception("Singular matrix");


            // swap
            if (max != i)
                for (int j = i; j <= n; j++) { double tmp = M[i, j]; M[i, j] = M[max, j]; M[max, j] = tmp; }


            // normalize
            double piv = M[i, i];
            for (int j = i; j <= n; j++) M[i, j] /= piv;


            // eliminate
            for (int r = 0; r < n; r++)
            {
                if (r == i) continue;
                double factor = M[r, i];
                for (int c = i; c <= n; c++) M[r, c] -= factor * M[i, c];
            }
        }


        double[] x = new double[n];
        for (int i = 0; i < n; i++) x[i] = M[i, n];
        return x;
    }
}
