using System;

namespace Lab2
{
    /// <summary>
    /// Клас для розв'язання системи лінійних рівнянь
    /// методом Крамера.
    /// </summary>

    public static class CramerSolver
    {
        /// <summary>
        /// Розв'язує систему рівнянь методом Крамера.
        /// </summary>
        /// <param name="A">Матриця коефіцієнтів</param>
        /// <param name="B">Вектор вільних членів</param>
        /// <returns>Масив розв'язків</returns>

        public static double[] Solve(Matrix A, double[] B)
        {
            int n = A.Size;
            double detA = A.Determinant();

            if (detA == 0)
                throw new Exception("Система не має єдиного розв'язку");

            double[] result = new double[n];

            for (int i = 0; i < n; i++)
            {
                Matrix Ai = A.ReplaceColumn(i, B);
                result[i] = Ai.Determinant() / detA;
            }

            return result;
        }
    }
}
